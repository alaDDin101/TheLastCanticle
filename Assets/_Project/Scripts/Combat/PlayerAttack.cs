using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerMovement))]
public class PlayerAttack : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private float attackCooldown = 0.35f;
    [SerializeField] private float hitboxDuration = 0.1f;
    [SerializeField] private Vector2 hitboxSize = new Vector2(0.95f, 1.2f);
    [SerializeField] private float hitboxOffset = 0.72f;
    [Header("Down Attack / Pogo")]
    [SerializeField] private Vector2 downHitboxSize = new Vector2(1.2f, 0.95f);
    [SerializeField] private float downHitboxOffset = 0.85f;
    [SerializeField] private float pogoBounceVelocity = 11.5f;
    [Header("Hit Feel")]
    [SerializeField] private float hitstopDuration = 0.05f;
    [SerializeField] private float hitstopTimeScale = 0.05f;
    [SerializeField] private float recoilSpeed = 2.5f;
    [SerializeField] private float recoilDuration = 0.08f;
    [SerializeField] private float attackBufferTime = 0.15f;
    [SerializeField] private LayerMask hitMask = ~0;

    private PlayerMovement movement;
    private PlayerInput playerInput;
    private InputAction attackAction;
    private float cooldownTimer;
    private float hitboxTimer;
    private int swingFacing = 1;
    private bool swingHasHit;
    private bool swingIsDown;
    private bool swingIsUp;
    private bool pogoApplied;
    private float attackBufferTimer;
    private float hitstopTimer;
    private bool hitstopActive;

    public bool IsAttacking => hitboxTimer > 0f;
    public int SwingCount { get; private set; }

    /// <summary>When true, attack presses are ignored (for example while healing).</summary>
    public bool InputLocked { get; set; }
    public bool ScourgeOwned { get; set; }

    /// <summary>Raised at most once per swing, the first time that swing lands a hit.</summary>
    public event System.Action<int> SwingHit;
    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        playerInput = GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        CacheAttackAction();
    }
    private void OnDisable()
    {
        EndHitstop();
    }

    /// <summary>
    /// Drops any swing in progress and attack presses buffered while control was off.
    /// </summary>
    public void ResetForRespawn()
    {
        EndHitstop();
        attackBufferTimer = 0f;
        cooldownTimer = 0f;
        hitboxTimer = 0f;
        swingIsDown = false;
        pogoApplied = false;
    }

    public void OnAttack(InputValue value)
    {
        if (value.isPressed && !InputLocked)
        {
            attackBufferTimer = attackBufferTime;
        }
    }

    private void Update()
    {
        if (hitstopActive)
        {
            hitstopTimer -= Time.unscaledDeltaTime;
            if (hitstopTimer <= 0f)
            {
                EndHitstop();
            }
        }

        CacheAttackAction();
        if (attackAction != null && attackAction.WasPressedThisFrame() && !InputLocked)
        {
            attackBufferTimer = attackBufferTime;
        }

        if (InputLocked)
        {
            attackBufferTimer = 0f;
        }
        else if (attackBufferTimer > 0f)
        {
            attackBufferTimer = Mathf.Max(0f, attackBufferTimer - Time.unscaledDeltaTime);
        }

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        if (hitboxTimer > 0f)
        {
            hitboxTimer -= Time.deltaTime;
            ResolveHits();
        }

        if (attackBufferTimer > 0f && !InputLocked)
        {
            TryStartSwing();
        }
    }
    private bool TryStartSwing()
    {
        if (!ScourgeOwned)
        {
            attackBufferTimer = 0f;
            return false;
        }
        if (cooldownTimer > 0f)
        {
            return false;
        }

        attackBufferTimer = 0f;

        // Lock facing for the whole swing so turning mid-swing cannot flip the hitbox.
        swingFacing = movement.Facing;
        swingIsDown = !movement.IsGrounded()
                && !movement.IsOnLedge
                && movement.MoveInput.y < -0.5f;
        swingIsUp = !swingIsDown && movement.MoveInput.y > 0.5f;
        pogoApplied = false;
        swingHasHit = false;
        cooldownTimer = attackCooldown;
        hitboxTimer = hitboxDuration;
        SwingCount++;
        ResolveHits();
        return true;

    }

    private void ResolveHits()
    {
        Vector2 center = GetHitboxCenter();
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, GetHitboxSize(), 0f, hitMask);
        for (int i = 0; i < hits.Length; i++)
        {
            DummyTarget dummy = hits[i].GetComponent<DummyTarget>();
            if (dummy == null)
            {
                dummy = hits[i].GetComponentInParent<DummyTarget>();
            }

            if (dummy != null)
            {
                if (!swingHasHit && dummy.ReceiveHit(swingFacing))
                {
                    swingHasHit = true;
                    if (dummy.GrantsResource)
                    {
                        SwingHit?.Invoke(swingIsDown ? 10 : 20);
                    }

                    if (!swingIsDown)
                    {
                        StartHitstop();
                        movement.ApplyAttackRecoil(-swingFacing, recoilSpeed, recoilDuration);
                    }

                    TryPogo();
                }

                continue;
            }

            if (swingIsDown)
            {
                DamageZone zone = hits[i].GetComponent<DamageZone>();
                if (zone == null)
                {
                    zone = hits[i].GetComponentInParent<DamageZone>();
                }

                if (zone != null && zone.AllowPogo)
                {
                    

                    TryPogo();
                }
            }
        }
    }

    private void TryPogo()
    {
        if (!swingIsDown || pogoApplied)
        {
            return;
        }

        pogoApplied = true;
        movement.ApplyPogoBounce(pogoBounceVelocity);
    }
    private void StartHitstop()
    {
        if (hitstopDuration <= 0f)
        {
            return;
        }

        hitstopActive = true;
        hitstopTimer = hitstopDuration;
        Time.timeScale = hitstopTimeScale;
    }

    private void EndHitstop()
    {
        if (!hitstopActive)
        {
            return;
        }

        hitstopActive = false;
        hitstopTimer = 0f;
        Time.timeScale = 1f;
    }

    private Vector2 GetHitboxCenter()
    {
        if (swingIsDown)
        {
            return (Vector2)transform.position + new Vector2(0f, -downHitboxOffset);
        }

        if (swingIsUp)
        {
            return (Vector2)transform.position + new Vector2(0f, 0.95f);
        }

        return (Vector2)transform.position + new Vector2(hitboxOffset * swingFacing, 0f);
    }

    private Vector2 GetHitboxSize()
    {
        if (swingIsDown) return downHitboxSize;
        if (swingIsUp) return new Vector2(1.2f, 0.95f);
        return hitboxSize;
    }
    private void CacheAttackAction()
    {
        if (attackAction != null)
        {
            return;
        }

        if (playerInput == null)
        {
            playerInput = GetComponent<PlayerInput>();
        }

        if (playerInput != null && playerInput.actions != null)
        {
            attackAction = playerInput.actions.FindAction("Attack");
        }
    }

    private void OnDrawGizmosSelected()
    {
        int facing = 1;
        PlayerMovement playerMovement = movement != null ? movement : GetComponent<PlayerMovement>();
        if (playerMovement != null)
        {
            facing = IsAttacking ? swingFacing : playerMovement.Facing;
        }

        Gizmos.color = Color.red;
        Vector2 center = IsAttacking
            ? GetHitboxCenter()
            : (Vector2)transform.position + new Vector2(hitboxOffset * facing, 0f);
        Gizmos.DrawWireCube(center, IsAttacking ? GetHitboxSize() : hitboxSize);

    }
}
