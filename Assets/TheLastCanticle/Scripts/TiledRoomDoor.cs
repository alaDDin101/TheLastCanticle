using UnityEngine;

/// <summary>
/// Visible room door. Walking into it loads the connected room.
/// </summary>
public class TiledRoomDoor : MonoBehaviour
{
    public string RoomId;
    public string DoorId;
    public string Label;
    public string DestRoom;
    public string DestDoor;
    public Vector3 ArriveOffset = new Vector3(1.4f, 0.8f, 0f);
    public Color DoorColor = Color.yellow;

    private TiledRoomPlaytest playtest;
    private float ignoreUntil;

    public void Bind(TiledRoomPlaytest owner)
    {
        playtest = owner;
        ignoreUntil = Time.time + 0.45f;
    }

    public Vector3 GetArrivePosition()
    {
        return transform.position + ArriveOffset;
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
        if (playtest == null || Time.time < ignoreUntil)
        {
            return;
        }

        if (other.GetComponentInParent<PlayerMovement>() == null)
        {
            return;
        }

        playtest.TravelThroughDoor(DestRoom, DestDoor, Label);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = DoorColor;
        Gizmos.DrawWireCube(transform.position, new Vector3(1.8f, 3.6f, 0.1f));
#if UNITY_EDITOR
        UnityEditor.Handles.Label(
            transform.position + Vector3.up * 2.3f,
            Label,
            new GUIStyle
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            }
        );
#endif
    }
}
