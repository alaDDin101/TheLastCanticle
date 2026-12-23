using UnityEngine;

/// <summary>
/// One room rectangle in a single-scene layout. Camera bounds, default spawn,
/// and the kill plane all come from this area when the player arrives.
/// </summary>
public class RoomArea : MonoBehaviour
{
    [SerializeField] private string roomId = "Room";
    [SerializeField] private Vector2 minBounds = new Vector2(-12f, -9f);
    [SerializeField] private Vector2 maxBounds = new Vector2(12f, 8f);
    [SerializeField] private Vector3 defaultSpawn = new Vector3(0f, -6.62f, 0f);
    [SerializeField] private float killPlaneY = -11f;

    public string RoomId => string.IsNullOrEmpty(roomId) ? name : roomId;
    public Vector2 MinBounds => minBounds;
    public Vector2 MaxBounds => maxBounds;
    public Vector3 DefaultSpawn => defaultSpawn;
    public float KillPlaneY => killPlaneY;

    public void Configure(
        string id,
        Vector2 min,
        Vector2 max,
        Vector3 spawn,
        float killPlane)
    {
        roomId = id;
        minBounds = min;
        maxBounds = max;
        defaultSpawn = spawn;
        killPlaneY = killPlane;
        name = id;
    }

    public bool Contains(Vector3 position)
    {
        return position.x >= minBounds.x
            && position.x <= maxBounds.x
            && position.y >= minBounds.y
            && position.y <= maxBounds.y;
    }

    private void OnDrawGizmos()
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

        Gizmos.color = new Color(0.95f, 0.75f, 0.25f, 0.85f);
        Gizmos.DrawWireCube(center, size);
        Gizmos.DrawSphere(defaultSpawn, 0.18f);
    }
}
