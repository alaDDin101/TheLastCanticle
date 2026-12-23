using UnityEngine;

/// <summary>
/// Remembers the last grounded, non-hazard stand and teleports the player
/// back there after a spike or pit hit. Recovery always runs, even while
/// invincible, and never records a point in the air, on a hazard, or mid-knockback.
/// </summary>
[DefaultExecutionOrder(50)]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerHealth))]
public class PlayerSafeGround : MonoBehaviour
{
    [SerializeField] private float maxStableVerticalSpeed = 0.45f;
    [SerializeField] private float killPlaneY = -11f;
    [SerializeField] private float hazardClearance = 0.08f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private PlayerMovement movement;
    private PlayerHealth health;
    private Collider2D bodyCollider;
    private CameraFollow cameraFollow;
    private Vector3 spawnPosition;
    private Vector3 lastSafePosition;
    private int lastSafeFacing = 1;
    private readonly Collider2D[] overlapBuffer = new Collider2D[12];
    private ContactFilter2D overlapFilter;
    private int recoverFrame = -1;

    public bool IsRecovering { get; private set; }
    public bool RecoveredThisFrame => recoverFrame == Time.frameCount;
    public Vector3 LastSafePosition => lastSafePosition;
    public int RecoverCount { get; private set; }

    public event System.Action Recovered;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();
        health = GetComponent<PlayerHealth>();
        bodyCollider = GetComponent<Collider2D>();
        overlapFilter = ContactFilter2D.noFilter;
        overlapFilter.useTriggers = true;

        if (groundLayer.value == 0)
        {
            groundLayer = LayerMask.GetMask("Ground");
        }

        spawnPosition = transform.position;
        lastSafePosition = spawnPosition;
        lastSafeFacing = movement != null ? movement.Facing : 1;
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.Respawned += OnRespawned;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.Respawned -= OnRespawned;
        }
    }

    private void FixedUpdate()
    {
        if (health != null && health.IsDead)
        {
            return;
        }

        if (transform.position.y < killPlaneY)
        {
            HazardContact.Apply(bodyCollider, 1);
            return;
        }

        TryRecordSafeGround();
    }

    public void Recover()
    {
        if (IsRecovering || (health != null && health.IsDead))
        {
            return;
        }

        IsRecovering = true;
        RecoverCount++;

        Vector3 destination = ChooseRecoveryPoint();
        transform.position = destination;
        rb.position = destination;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        if (movement != null)
        {
            movement.RestoreFacing(lastSafeFacing);
            movement.ResetForRespawn();
        }

        SnapCamera();
        Recovered?.Invoke();
        recoverFrame = Time.frameCount;
        IsRecovering = false;
    }

    private void TryRecordSafeGround()
    {
        if (IsRecovering || movement == null || rb == null)
        {
            return;
        }

        if (!movement.IsGrounded())
        {
            return;
        }

        if (Mathf.Abs(rb.linearVelocity.y) > maxStableVerticalSpeed)
        {
            return;
        }

        if (OverlapsHazard(transform.position))
        {
            return;
        }

        lastSafePosition = transform.position;
        lastSafeFacing = movement.Facing;
    }

    private Vector3 ChooseRecoveryPoint()
    {
        if (IsSafeStand(lastSafePosition))
        {
            return lastSafePosition;
        }

        Vector3 towardSpawn = lastSafePosition;
        float step = Mathf.Sign(spawnPosition.x - lastSafePosition.x);
        if (Mathf.Abs(step) < 0.01f)
        {
            step = -1f;
        }

        for (int i = 1; i <= 8; i++)
        {
            towardSpawn.x = lastSafePosition.x + step * 0.45f * i;
            towardSpawn.y = lastSafePosition.y;
            if (IsSafeStand(towardSpawn))
            {
                lastSafePosition = towardSpawn;
                return towardSpawn;
            }
        }

        lastSafePosition = spawnPosition;
        lastSafeFacing = 1;
        return spawnPosition;
    }

    private bool IsSafeStand(Vector3 position)
    {
        if (OverlapsHazard(position))
        {
            return false;
        }

        Vector2 groundCheck = new Vector2(position.x, position.y - 0.7f);
        return Physics2D.OverlapCircle(groundCheck, 0.2f, groundLayer);
    }

    private bool OverlapsHazard(Vector3 position)
    {
        Vector2 size = bodyCollider != null
            ? (Vector2)bodyCollider.bounds.size + Vector2.one * hazardClearance
            : new Vector2(0.9f, 1.6f);

        int count = Physics2D.OverlapBox(
            position,
            size,
            0f,
            overlapFilter,
            overlapBuffer
        );

        for (int i = 0; i < count; i++)
        {
            Collider2D hit = overlapBuffer[i];
            if (hit == null || hit.transform.IsChildOf(transform) || hit.transform == transform)
            {
                continue;
            }

            if (hit.GetComponentInParent<HazardVolume>() != null)
            {
                return true;
            }
        }

        return false;
    }

    private void OnRespawned()
    {
        lastSafePosition = transform.position;
        lastSafeFacing = movement != null ? movement.Facing : 1;
        spawnPosition = transform.position;
        IsRecovering = false;
    }

    private void SnapCamera()
    {
        if (cameraFollow == null)
        {
            cameraFollow = FindAnyObjectByType<CameraFollow>();
        }

        if (cameraFollow != null)
        {
            cameraFollow.SnapToTarget();
        }
    }
}
