using UnityEngine;

[RequireComponent(typeof(DummyTarget))]
[RequireComponent(typeof(Collider2D))]
public class FirstEnemy : MonoBehaviour
{
    private enum State
    {
        Patrol,
        Chase,
        Telegraph,
        Strike,
        Recovery,
        Return
    }

    [Header("Health")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float respawnDelay = 2f;
    [SerializeField] private float staggerDuration = 0.25f;
    [SerializeField] private float staggerImmunityDuration = 0.4f;

    [Header("Movement")]
    [SerializeField] private float patrolRange = 2f;
    [SerializeField] private float patrolSpeed = 1f;
    [SerializeField] private float aggroRange = 5f;
    [SerializeField] private float chaseSpeed = 2f;
    [SerializeField] private float leashRange = 8f;

    [Header("Attack")]
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float telegraphDuration = 0.5f;
    [SerializeField] private float strikeDuration = 0.18f;
    [SerializeField] private float strikeSpeed = 6f;
    [SerializeField] private float recoveryDuration = 0.8f;

    [Header("Hazard")]
    [SerializeField] private float hazardInvincibilityDuration = 0.8f;
    [SerializeField] private float hazardKnockoutSpeed = 3f;

    private DummyTarget dummy;
    private Collider2D bodyCollider;
    private SpriteRenderer[] renderers;
    private Color[] baseColors;
    private PlayerHealth player;
    private Vector3 homePosition;
    private Vector3 baseScale;
    private State state = State.Patrol;
    private int health;
    private int facing = 1;
    private int patrolDirection = 1;
    private float respawnTimer;
    private float staggerTimer;
    private float staggerImmunityTimer;
    private float stateTimer;
    private float knockbackTimer;
    private float knockbackVelocityX;
    private float hazardInvincibilityTimer;
    private bool strikeHasHit;

    public bool IsAlive => health > 0;
    public bool IsStaggered => staggerTimer > 0f;
    public int LastHitFacing { get; private set; } = 1;
    public Vector3 HomePosition => homePosition;

    private void Awake()
    {
        dummy = GetComponent<DummyTarget>();
        dummy.ExternalMovement = true;
        bodyCollider = GetComponent<Collider2D>();
        bodyCollider.isTrigger = true;
        renderers = GetComponentsInChildren<SpriteRenderer>(true);
        baseColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            baseColors[i] = renderers[i].color;
        }

        homePosition = transform.position;
        baseScale = transform.localScale;
        health = maxHealth;
    }

    private void OnEnable()
    {
        dummy.HitLanded += OnHitLanded;
    }

    private void OnDisable()
    {
        dummy.HitLanded -= OnHitLanded;
    }

    private void OnHitLanded(int fromFacing)
    {
        if (!IsAlive)
        {
            return;
        }

        LastHitFacing = fromFacing;
        knockbackVelocityX = fromFacing * 2.5f;
        knockbackTimer = 0.15f;
        TakeDamage(1, true);
    }

    public void TakeDamage(int amount)
    {
        TakeDamage(amount, true);
    }   
    public void ApplyStun(float duration)
    {
        if (!IsAlive || staggerImmunityTimer > 0f)
        {
            return;
        }

        staggerTimer = duration;
        staggerImmunityTimer = duration + staggerImmunityDuration;
        state = State.Chase;
        ResetVisuals();
    }
    public void ResetEnemy()
    {
        Respawn();
    }
    private void TakeDamage(int amount, bool canStagger)
    {
        if (!IsAlive || amount <= 0)
        {
            return;
        }

        health -= amount;

        if (canStagger && staggerImmunityTimer <= 0f)
        {
            staggerTimer = staggerDuration;
            staggerImmunityTimer = staggerDuration + staggerImmunityDuration;
            state = State.Chase;
            ResetVisuals();
        }

        if (health <= 0)
        {
            Die();
        }
    }

    public void TakeHazardDamage(bool allowPogo, Vector2 sourcePosition)
    {
        if (!IsAlive || hazardInvincibilityTimer > 0f)
        {
            return;
        }

        hazardInvincibilityTimer = hazardInvincibilityDuration;
        int direction = transform.position.x >= sourcePosition.x ? 1 : -1;
        knockbackVelocityX = direction * hazardKnockoutSpeed;
        knockbackTimer = 0.25f;
        TakeDamage(allowPogo ? 1 : 2, true);
    }

    private void Die()
    {
        PlayerHeal heal = FindAnyObjectByType<PlayerHeal>();
        if (heal != null) heal.AddRecollection(20);
        SaveService.Current.currency += 30;
        SaveService.Save();
        respawnTimer = respawnDelay;
        bodyCollider.enabled = false;
        ResetVisuals();
        foreach (SpriteRenderer spriteRenderer in renderers)
        {
            spriteRenderer.enabled = false;
        }
    }

    private void Respawn()
    {
        health = maxHealth;
        staggerTimer = 0f;
        staggerImmunityTimer = 0f;
        knockbackTimer = 0f;
        hazardInvincibilityTimer = 0f;
        state = State.Patrol;
        transform.position = homePosition;
        bodyCollider.enabled = true;
        foreach (SpriteRenderer spriteRenderer in renderers)
        {
            spriteRenderer.enabled = true;
        }

        ResetVisuals();
    }

    private void Update()
    {
        TickTimers();

        if (!IsAlive)
        {
            respawnTimer -= Time.deltaTime;
            if (respawnTimer <= 0f)
            {
                Respawn();
            }

            return;
        }

        if (player == null)
        {
            player = FindFirstObjectByType<PlayerHealth>();
        }

        if (knockbackTimer > 0f)
        {
            Move(knockbackVelocityX, true);
            return;
        }

        if (IsStaggered)
        {
            return;
        }

        switch (state)
        {
            case State.Patrol:
                UpdatePatrol();
                break;
            case State.Chase:
                UpdateChase();
                break;
            case State.Telegraph:
                UpdateTelegraph();
                break;
            case State.Strike:
                UpdateStrike();
                break;
            case State.Recovery:
                UpdateRecovery();
                break;
            case State.Return:
                UpdateReturn();
                break;
        }
    }

    private void TickTimers()
    {
        staggerTimer = Mathf.Max(0f, staggerTimer - Time.deltaTime);
        staggerImmunityTimer = Mathf.Max(0f, staggerImmunityTimer - Time.deltaTime);
        knockbackTimer = Mathf.Max(0f, knockbackTimer - Time.deltaTime);
        hazardInvincibilityTimer = Mathf.Max(0f, hazardInvincibilityTimer - Time.deltaTime);
    }

    private bool PlayerInAggroRange()
    {
        if (player == null || player.IsDead)
        {
            return false;
        }

        Vector2 delta = player.transform.position - transform.position;
        return Mathf.Abs(delta.x) <= aggroRange && Mathf.Abs(delta.y) <= 2f;
    }

    private void UpdatePatrol()
    {
        if (PlayerInAggroRange())
        {
            state = State.Chase;
            return;
        }

        float offset = transform.position.x - homePosition.x;
        if (offset >= patrolRange)
        {
            patrolDirection = -1;
        }
        else if (offset <= -patrolRange)
        {
            patrolDirection = 1;
        }

        facing = patrolDirection;
        if (!Move(facing * patrolSpeed, false))
        {
            patrolDirection = -patrolDirection;
        }
    }

    private void UpdateChase()
    {
        if (!PlayerInAggroRange()
            || Mathf.Abs(transform.position.x - homePosition.x) > leashRange)
        {
            state = State.Return;
            return;
        }

        float deltaX = player.transform.position.x - transform.position.x;
        facing = deltaX >= 0f ? 1 : -1;
        ApplyFacing();

        if (Mathf.Abs(deltaX) <= attackRange)
        {
            state = State.Telegraph;
            stateTimer = telegraphDuration;
            return;
        }

        Move(facing * chaseSpeed, false);
    }

    private void UpdateTelegraph()
    {
        stateTimer -= Time.deltaTime;
        transform.rotation = Quaternion.Euler(0f, 0f, -12f * facing);
        SetRendererColor(new Color(1f, 0.45f, 0.1f, 1f));

        if (stateTimer <= 0f)
        {
            ResetVisuals();
            state = State.Strike;
            stateTimer = strikeDuration;
            strikeHasHit = false;
        }
    }

    private void UpdateStrike()
    {
        stateTimer -= Time.deltaTime;
        Move(facing * strikeSpeed, true);

        if (!strikeHasHit)
        {
            Vector2 center = (Vector2)transform.position + new Vector2(facing * 0.8f, 0f);
            Collider2D[] hits = Physics2D.OverlapBoxAll(center, new Vector2(1.2f, 1.1f), 0f);
            for (int i = 0; i < hits.Length; i++)
            {
                PlayerHealth hitPlayer = hits[i].GetComponentInParent<PlayerHealth>();
                if (hitPlayer != null && !hitPlayer.IsDead)
                {
                    strikeHasHit = true;
                    hitPlayer.TakeDamage(1, transform.position);
                    break;
                }
            }
        }

        if (stateTimer <= 0f)
        {
            state = State.Recovery;
            stateTimer = recoveryDuration;
        }
    }

    private void UpdateRecovery()
    {
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f)
        {
            state = PlayerInAggroRange() ? State.Chase : State.Return;
        }
    }

    private void UpdateReturn()
    {
        if (PlayerInAggroRange()
            && Mathf.Abs(transform.position.x - homePosition.x) <= leashRange)
        {
            state = State.Chase;
            return;
        }

        float deltaX = homePosition.x - transform.position.x;
        if (Mathf.Abs(deltaX) <= 0.1f)
        {
            state = State.Patrol;
            return;
        }

        facing = deltaX >= 0f ? 1 : -1;
        Move(facing * chaseSpeed, false);
    }

    private bool Move(float velocityX, bool ignoreHazard)
    {
        ApplyFacing();
        Vector3 next = transform.position + new Vector3(velocityX * Time.deltaTime, 0f, 0f);
        next.y = homePosition.y;

        if (!ignoreHazard && HazardAhead(next))
        {
            return false;
        }

        transform.position = next;
        return true;
    }

    private bool HazardAhead(Vector3 position)
    {
        Vector2 check = new Vector2(position.x + facing * 0.55f, position.y - 0.2f);
        Collider2D[] hits = Physics2D.OverlapCircleAll(check, 0.3f);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].GetComponentInParent<DamageZone>() != null)
            {
                return true;
            }
        }

        return false;
    }

    private void ApplyFacing()
    {
        transform.localScale = new Vector3(
            Mathf.Abs(baseScale.x) * facing,
            baseScale.y,
            baseScale.z
        );
    }

    private void SetRendererColor(Color color)
    {
        foreach (SpriteRenderer spriteRenderer in renderers)
        {
            spriteRenderer.color = color;
        }
    }

    private void ResetVisuals()
    {
        transform.rotation = Quaternion.identity;
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].color = baseColors[i];
        }
    }
}