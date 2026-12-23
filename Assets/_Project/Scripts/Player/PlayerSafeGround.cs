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
    [Tooltip("Extra ground that must exist past each side of the body before a stand is recorded.")]
    [SerializeField] private float footingMargin = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private PlayerMovement movement;
    private PlayerHealth health;
    private Collider2D bodyCollider;
    private Transform groundCheck;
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
    public float KillPlaneY => killPlaneY;

    public event System.Action Recovered;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();
        health = GetComponent<PlayerHealth>();
        bodyCollider = GetComponent<Collider2D>();
        groundCheck = transform.Find("GroundCheck");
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

    /// <summary>
    /// Drops last-safe-ground from the previous room so a pit or kill-plane
    /// hit cannot send the player back through a doorway.
    /// </summary>
    public void ResetForRoom(Vector3 position, float roomKillPlaneY)
    {
        spawnPosition = position;
        lastSafePosition = position;
        lastSafeFacing = movement != null ? movement.Facing : 1;
        killPlaneY = roomKillPlaneY;
        IsRecovering = false;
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

        if (OverlapsHazard(transform.position) || !HasSolidFooting(transform.position))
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

        float away = lastSafeFacing >= 0 ? -1f : 1f;
        if (TryFindSafeStand(lastSafePosition, away, out Vector3 inset))
        {
            lastSafePosition = inset;
            return inset;
        }

        if (TryFindSafeStand(lastSafePosition, -away, out inset))
        {
            lastSafePosition = inset;
            return inset;
        }

        lastSafePosition = spawnPosition;
        lastSafeFacing = 1;
        return spawnPosition;
    }

    private bool TryFindSafeStand(Vector3 origin, float direction, out Vector3 stand)
    {
        stand = origin;
        for (int i = 1; i <= 12; i++)
        {
            stand = origin;
            stand.x = origin.x + direction * 0.25f * i;
            if (IsSafeStand(stand))
            {
                return true;
            }
        }

        return false;
    }

    private bool IsSafeStand(Vector3 position)
    {
        return !OverlapsHazard(position) && HasSolidFooting(position);
    }

    private bool HasSolidFooting(Vector3 position)
    {
        float halfWidth = 0.41f;
        if (bodyCollider != null)
        {
            halfWidth = Mathf.Max(0.22f, bodyCollider.bounds.extents.x);
        }

        float support = halfWidth + Mathf.Max(0.05f, footingMargin);

        float footOffset = -0.56f;
        if (groundCheck != null)
        {
            footOffset = groundCheck.position.y - transform.position.y;
        }

        float footY = position.y + footOffset;
        const float radius = 0.1f;
        return HitsGround(position.x, footY, radius)
            && HitsGround(position.x - support, footY, radius)
            && HitsGround(position.x + support, footY, radius);
    }

    private bool HitsGround(float x, float y, float radius)
    {
        return Physics2D.OverlapCircle(new Vector2(x, y), radius, groundLayer);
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
