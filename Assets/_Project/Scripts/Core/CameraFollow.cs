using UnityEngine;

/// <summary>
/// Smoothly follows the player in LateUpdate, looks ahead in the facing
/// direction, and keeps the orthographic view inside the current room.
/// Room bounds are serialized so each room can set its own rectangle.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothTime = 0.12f;
    [SerializeField] private float verticalSmoothTime = 0.07f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1.15f, -10f);

    [Header("Look Ahead")]
    [SerializeField] private float lookAheadDistance = 1.75f;
    [SerializeField] private float lookAheadSmoothTime = 0.25f;

    [Header("Room Bounds")]
    [Tooltip("World-space room rectangle. The camera view edges stay inside these bounds.")]
    [SerializeField] private Vector2 minBounds = new Vector2(-100f, -100f);
    [SerializeField] private Vector2 maxBounds = new Vector2(100f, 100f);

    [Header("Snap")]
    [Tooltip("If the target jumps farther than this in one frame, snap instead of panning.")]
    [SerializeField] private float teleportSnapDistance = 4f;

    private Camera cam;
    private PlayerMovement movement;
    private PlayerHealth health;
    private PlayerSafeGround safeGround;
    private Rigidbody2D targetBody;
    private Vector3 followVelocity;
    private float lookAhead;
    private float lookAheadVelocity;
    private Vector3 lastTargetPosition;
    private bool hasLastTargetPosition;
    private bool snapRequested;

    public Vector2 MinBounds => minBounds;
    public Vector2 MaxBounds => maxBounds;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void OnEnable()
    {
        BindHealth();
        BindSafeGround();
    }

    private void OnDisable()
    {
        UnbindHealth();
        UnbindSafeGround();
    }

    /// <summary>
    /// Replaces the room rectangle. Phase 2 rooms can call this when the
    /// active room changes; until then each scene sets the serialized values.
    /// </summary>
    public void SetRoomBounds(Vector2 min, Vector2 max)
    {
        minBounds = min;
        maxBounds = max;
    }

    /// <summary>
    /// Instantly places the camera on the follow target. Use after a respawn
    /// or any other teleport so the view does not pan across the room.
    /// </summary>
    public void SnapToTarget()
    {
        snapRequested = true;
        followVelocity = Vector3.zero;
        lookAheadVelocity = 0f;

        if (target == null)
        {
            ResolveTarget();
        }

        if (target == null)
        {
            return;
        }

        lookAhead = DesiredLookAhead();
        Vector3 snapped = ClampToRoom(BuildDesiredPosition());
        transform.position = snapped;
        lastTargetPosition = target.position;
        hasLastTargetPosition = true;
        snapRequested = false;
    }

    private void LateUpdate()
    {
        ResolveTarget();
        if (target == null)
        {
            return;
        }

        BindHealth();
        BindSafeGround();
        CacheTargetComponents();

        bool teleported = TargetTeleported();
        UpdateLookAhead();

        Vector3 desired = ClampToRoom(BuildDesiredPosition());

        if (snapRequested || !hasLastTargetPosition || teleported)
        {
            followVelocity = Vector3.zero;
            lookAheadVelocity = 0f;
            lookAhead = DesiredLookAhead();
            desired = ClampToRoom(BuildDesiredPosition());
            transform.position = desired;
        }
        else
        {
            Vector3 next;
            next.x = Mathf.SmoothDamp(
                transform.position.x,
                desired.x,
                ref followVelocity.x,
                smoothTime
            );
            next.y = Mathf.SmoothDamp(
                transform.position.y,
                desired.y,
                ref followVelocity.y,
                verticalSmoothTime
            );
            next.z = offset.z;
            transform.position = ClampToRoom(next);
        }

        lastTargetPosition = target.position;
        hasLastTargetPosition = true;
        snapRequested = false;
    }

    private void ResolveTarget()
    {
        if (target != null)
        {
            return;
        }

        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            target = player.transform;
            CacheTargetComponents();
        }
    }

    private void CacheTargetComponents()
    {
        if (target == null)
        {
            return;
        }

        if (movement == null)
        {
            movement = target.GetComponent<PlayerMovement>();
        }

        if (targetBody == null)
        {
            targetBody = target.GetComponent<Rigidbody2D>();
        }

        if (health == null)
        {
            health = target.GetComponent<PlayerHealth>();
            BindHealth();
        }

        if (safeGround == null)
        {
            safeGround = target.GetComponent<PlayerSafeGround>();
            BindSafeGround();
        }
    }

    private void BindHealth()
    {
        if (health == null && target != null)
        {
            health = target.GetComponent<PlayerHealth>();
        }

        if (health == null)
        {
            return;
        }

        health.Respawned -= OnPlayerRespawned;
        health.Respawned += OnPlayerRespawned;
    }

    private void UnbindHealth()
    {
        if (health != null)
        {
            health.Respawned -= OnPlayerRespawned;
        }
    }

    private void OnPlayerRespawned()
    {
        SnapToTarget();
    }

    private void BindSafeGround()
    {
        if (safeGround == null && target != null)
        {
            safeGround = target.GetComponent<PlayerSafeGround>();
        }

        if (safeGround == null)
        {
            return;
        }

        safeGround.Recovered -= OnPlayerRecovered;
        safeGround.Recovered += OnPlayerRecovered;
    }

    private void UnbindSafeGround()
    {
        if (safeGround != null)
        {
            safeGround.Recovered -= OnPlayerRecovered;
        }
    }

    private void OnPlayerRecovered()
    {
        SnapToTarget();
    }

    private bool TargetTeleported()
    {
        if (!hasLastTargetPosition)
        {
            return true;
        }

        Vector3 delta = target.position - lastTargetPosition;
        if (delta.sqrMagnitude < teleportSnapDistance * teleportSnapDistance)
        {
            return false;
        }

        // A long frame hitch can move a falling player several units. Only
        // snap when the jump is also inconsistent with current velocity.
        if (targetBody != null)
        {
            Vector3 expected = lastTargetPosition
                + (Vector3)(targetBody.linearVelocity * Time.deltaTime);
            if ((target.position - expected).sqrMagnitude
                < teleportSnapDistance * teleportSnapDistance)
            {
                return false;
            }
        }

        return true;
    }

    private void UpdateLookAhead()
    {
        float desiredLookAhead = DesiredLookAhead();
        lookAhead = Mathf.SmoothDamp(
            lookAhead,
            desiredLookAhead,
            ref lookAheadVelocity,
            lookAheadSmoothTime
        );
    }

    private float DesiredLookAhead()
    {
        int facing = movement != null ? movement.Facing : 1;
        return facing * lookAheadDistance;
    }

    private Vector3 BuildDesiredPosition()
    {
        Vector3 desired = target.position + offset;
        desired.x += lookAhead;
        desired.z = offset.z;
        return desired;
    }

    private Vector3 ClampToRoom(Vector3 position)
    {
        float halfHeight = cam != null ? cam.orthographicSize : 5f;
        float aspect = cam != null ? cam.aspect : (16f / 9f);
        float halfWidth = halfHeight * aspect;

        position.x = ClampAxis(position.x, minBounds.x, maxBounds.x, halfWidth);
        position.y = ClampAxis(position.y, minBounds.y, maxBounds.y, halfHeight);
        position.z = offset.z;
        return position;
    }

    private static float ClampAxis(float value, float minBound, float maxBound, float halfExtent)
    {
        float minCenter = minBound + halfExtent;
        float maxCenter = maxBound - halfExtent;

        // Room is smaller than the view on this axis: stay centered.
        if (minCenter > maxCenter)
        {
            return (minBound + maxBound) * 0.5f;
        }

        return Mathf.Clamp(value, minCenter, maxCenter);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 center = new Vector3(
            (minBounds.x + maxBounds.x) * 0.5f,
            (minBounds.y + maxBounds.y) * 0.5f,
            0f
        );
        Vector3 size = new Vector3(
            maxBounds.x - minBounds.x,
            maxBounds.y - minBounds.y,
            0f
        );

        Gizmos.color = new Color(0.3f, 0.85f, 1f, 0.9f);
        Gizmos.DrawWireCube(center, size);
    }
}
