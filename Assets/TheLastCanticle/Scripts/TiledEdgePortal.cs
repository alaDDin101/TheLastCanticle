using SuperTiled2Unity;
using UnityEngine;

/// <summary>
/// Edge opening that moves the player into the paired room by walking,
/// jumping, or falling through. No interact key and no prompt.
/// </summary>
public class TiledEdgePortal : MonoBehaviour
{
    public string RoomId;
    public string TargetRoom;
    public string Edge;
    public string PortalType;
    public string Gate;
    public bool OneWay;
    public bool CanTravel;

    private TiledRoomPlaytest playtest;
    private float ignoreUntil;

    public void Bind(TiledRoomPlaytest owner)
    {
        playtest = owner;
        ignoreUntil = Time.time + 0.2f;
    }

    public void IgnoreBriefly()
    {
        ignoreUntil = Time.time + 0.45f;
    }

    public Vector3 GetInsideSpawn()
    {
        Vector3 center = ObjectCenter(transform);
        switch (Edge)
        {
            case "west":
                return center + new Vector3(1.6f, 0f, 0f);
            case "east":
                return center + new Vector3(-1.6f, 0f, 0f);
            case "ceiling":
                return center + new Vector3(0f, -1.8f, 0f);
            case "floor":
                return center + new Vector3(0f, 1.6f, 0f);
            default:
                return center;
        }
    }

    public static Vector3 ObjectCenter(Transform target)
    {
        SuperObject superObject = target.GetComponent<SuperObject>();
        if (superObject != null)
        {
            float width = superObject.m_Width / 32f;
            float height = superObject.m_Height / 32f;
            return target.position + new Vector3(width * 0.5f, -height * 0.5f, 0f);
        }

        return target.position;
    }

    public static Vector2 ObjectSize(Transform target)
    {
        SuperObject superObject = target.GetComponent<SuperObject>();
        if (superObject != null)
        {
            return new Vector2(
                Mathf.Max(0.5f, superObject.m_Width / 32f),
                Mathf.Max(0.5f, superObject.m_Height / 32f)
            );
        }

        return new Vector2(2f, 3f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryTravel(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryTravel(other);
    }

    private void TryTravel(Collider2D other)
    {
        if (!CanTravel || playtest == null || Time.time < ignoreUntil)
        {
            return;
        }

        if (other.GetComponentInParent<PlayerMovement>() == null
            && other.gameObject.name != "Player"
            && (other.transform.parent == null || other.transform.parent.name != "Player"))
        {
            return;
        }

        playtest.TravelThroughPortal(this);
    }
}
