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
    [SerializeField] private LayerMask hitMask = ~0;

    private PlayerMovement movement;
    private PlayerInput playerInput;
    private InputAction attackAction;
    private float cooldownTimer;
    private float hitboxTimer;
    private bool attackPressed;
    private int swingFacing = 1;
    private bool swingHasHit;

    public bool IsAttacking => hitboxTimer > 0f;
    public int SwingCount { get; private set; }

    /// <summary>When true, attack presses are ignored (for example while healing).</summary>
    public bool InputLocked { get; set; }

    /// <summary>Raised at most once per swing, the first time that swing lands a hit.</summary>
    public event System.Action SwingHit;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        playerInput = GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        CacheAttackAction();
    }

    /// <summary>
    /// Drops any swing in progress and attack presses buffered while control was off.
    /// </summary>
    public void ResetForRespawn()
    {
        attackPressed = false;
        cooldownTimer = 0f;
        hitboxTimer = 0f;
    }

    public void OnAttack(InputValue value)
    {
        if (value.isPressed)
        {
            attackPressed = true;
        }
    }

    private void Update()
    {
        CacheAttackAction();
        if (attackAction != null && attackAction.WasPressedThisFrame())
        {
            attackPressed = true;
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

        if (attackPressed)
        {
            attackPressed = false;
            if (!InputLocked)
            {
                TryStartSwing();
            }
        }
    }

    private void TryStartSwing()
    {
        if (cooldownTimer > 0f)
        {
            return;
        }

        // Lock facing for the whole swing so turning mid-swing cannot flip the hitbox.
        swingFacing = movement.Facing;
        swingHasHit = false;
        cooldownTimer = attackCooldown;
        hitboxTimer = hitboxDuration;
        SwingCount++;
        ResolveHits();
    }

    private void ResolveHits()
    {
        Vector2 center = GetHitboxCenter();
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, hitboxSize, 0f, hitMask);
        for (int i = 0; i < hits.Length; i++)
        {
            DummyTarget dummy = hits[i].GetComponent<DummyTarget>();
            if (dummy == null)
            {
                dummy = hits[i].GetComponentInParent<DummyTarget>();
            }

            if (dummy != null && dummy.ReceiveHit(swingFacing) && !swingHasHit)
            {
                // One landed swing = one SwingHit, however many frames the hitbox overlaps.
                swingHasHit = true;
                if (dummy.GrantsResource)
                {
                    SwingHit?.Invoke();
                }
            }
        }
    }

    private Vector2 GetHitboxCenter()
    {
        return (Vector2)transform.position + new Vector2(hitboxOffset * swingFacing, 0f);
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
        Vector2 center = (Vector2)transform.position + new Vector2(hitboxOffset * facing, 0f);
        Gizmos.DrawWireCube(center, hitboxSize);
    }
}
