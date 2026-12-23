using UnityEngine;

/// <summary>
/// Trigger volume on a door or room edge. Walking, jumping, or falling
/// through it asks RoomTransition to cut to the destination spawn.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class RoomDoor : MonoBehaviour
{
    [SerializeField] private RoomArea destinationRoom;
    [SerializeField] private Transform destinationSpawn;
    [SerializeField] private bool oneWay;

    public RoomArea DestinationRoom => destinationRoom;
    public bool OneWay => oneWay;

    public Vector3 DestinationPosition =>
        destinationSpawn != null
            ? destinationSpawn.position
            : destinationRoom != null
                ? destinationRoom.DefaultSpawn
                : transform.position;

    public void Configure(RoomArea destination, Transform spawn, bool isOneWay = false)
    {
        destinationRoom = destination;
        destinationSpawn = spawn;
        oneWay = isOneWay;
    }

    private void Reset()
    {
        Collider2D doorCollider = GetComponent<Collider2D>();
        if (doorCollider != null)
        {
            doorCollider.isTrigger = true;
        }
    }

    private void Awake()
    {
        Collider2D doorCollider = GetComponent<Collider2D>();
        if (doorCollider != null)
        {
            doorCollider.isTrigger = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryCross(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryCross(other);
    }

    private void TryCross(Collider2D other)
    {
        if (other == null)
        {
            return;
        }

        PlayerMovement movement = other.GetComponentInParent<PlayerMovement>();
        if (movement == null)
        {
            return;
        }

        RoomTransition transition = RoomTransition.Instance;
        if (transition != null)
        {
            transition.TryEnter(this, movement.transform);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = oneWay
            ? new Color(1f, 0.35f, 0.2f, 0.9f)
            : new Color(1f, 0.55f, 0.12f, 0.9f);
        Collider2D doorCollider = GetComponent<Collider2D>();
        if (doorCollider is BoxCollider2D box)
        {
            Gizmos.DrawWireCube(box.bounds.center, box.bounds.size);
        }
        else
        {
            Gizmos.DrawWireSphere(transform.position, 0.4f);
        }
    }
}
