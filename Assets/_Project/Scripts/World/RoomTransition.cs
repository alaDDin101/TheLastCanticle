using UnityEngine;

/// <summary>
/// Instant-cut room travel for a single scene. The same player object is
/// moved to the destination spawn; health, resource, facing, and control
/// stay intact. Camera bounds switch to the new room and snap immediately.
/// </summary>
[DefaultExecutionOrder(-40)]
public class RoomTransition : MonoBehaviour
{
    [SerializeField] private RoomArea startRoom;
    [SerializeField] private float retriggerDelay = 0.2f;

    private Transform player;
    private Rigidbody2D playerBody;
    private PlayerMovement movement;
    private PlayerHealth health;
    private PlayerSafeGround safeGround;
    private CameraFollow cameraFollow;
    private float ignoreUntil;
    private bool transitioning;

    public static RoomTransition Instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
    }

    public RoomArea CurrentRoom { get; private set; }
    public int TransitionCount { get; private set; }
    public RoomArea StartRoom => startRoom;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Start()
    {
        ResolvePlayer();
        if (startRoom != null)
        {
            ApplyRoom(startRoom, player != null ? player.position : startRoom.DefaultSpawn, true);
        }
    }

    public void ConfigureStartRoom(RoomArea room)
    {
        startRoom = room;
    }

    public bool TryEnter(RoomDoor door, Transform traveler)
    {
        if (door == null || traveler == null || transitioning)
        {
            return false;
        }

        if (Time.time < ignoreUntil)
        {
            return false;
        }

        if (door.DestinationRoom == null)
        {
            return false;
        }

        ResolvePlayer();
        if (player == null || traveler != player)
        {
            return false;
        }

        if (health != null && health.IsDead)
        {
            return false;
        }

        if (safeGround != null && safeGround.IsRecovering)
        {
            return false;
        }

        if (CurrentRoom != null && door.DestinationRoom == CurrentRoom)
        {
            return false;
        }

        EnterRoom(door.DestinationRoom, door.DestinationPosition);
        return true;
    }

    public void EnterRoom(RoomArea room, Vector3 arrival)
    {
        if (room == null)
        {
            return;
        }

        transitioning = true;
        ResolvePlayer();

        if (player != null)
        {
            player.position = arrival;
            if (playerBody != null)
            {
                playerBody.position = arrival;
                playerBody.linearVelocity = Vector2.zero;
                playerBody.angularVelocity = 0f;
            }
        }

        if (movement != null)
        {
            movement.ResetForRespawn();
        }

        ApplyRoom(room, arrival, true);
        TransitionCount++;
        ignoreUntil = Time.time + retriggerDelay;
        transitioning = false;
    }

    private void ApplyRoom(RoomArea room, Vector3 arrival, bool snapCamera)
    {
        CurrentRoom = room;

        if (health != null)
        {
            health.SetRespawnPoint(room.DefaultSpawn);
        }

        if (safeGround != null)
        {
            safeGround.ResetForRoom(arrival, room.KillPlaneY);
        }

        if (cameraFollow == null)
        {
            cameraFollow = FindAnyObjectByType<CameraFollow>();
        }

        if (cameraFollow != null)
        {
            cameraFollow.SetRoomBounds(room.MinBounds, room.MaxBounds);
            if (snapCamera)
            {
                cameraFollow.SnapToTarget();
            }
        }
    }

    private void ResolvePlayer()
    {
        if (player != null)
        {
            return;
        }

        GameObject playerObject = GameObject.Find("Player");
        if (playerObject == null)
        {
            return;
        }

        player = playerObject.transform;
        playerBody = playerObject.GetComponent<Rigidbody2D>();
        movement = playerObject.GetComponent<PlayerMovement>();
        health = playerObject.GetComponent<PlayerHealth>();
        safeGround = playerObject.GetComponent<PlayerSafeGround>();
        cameraFollow = FindAnyObjectByType<CameraFollow>();
    }
}
