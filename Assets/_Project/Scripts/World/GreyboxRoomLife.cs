using UnityEngine;

/// <summary>
/// Restores breakables and the shade line when the player re-enters a room.
/// Session-only; nothing is saved.
/// </summary>
public class GreyboxRoomLife : MonoBehaviour
{
    private RoomArea room;
    private GreyboxBreakable[] urns;
    private GreyboxShade shade;
    private bool wasInside;

    public void Configure(RoomArea area)
    {
        room = area;
        urns = GetComponentsInChildren<GreyboxBreakable>(true);
        shade = GetComponentInChildren<GreyboxShade>(true);
    }

    private void Update()
    {
        if (room == null || RoomTransition.Instance == null)
        {
            return;
        }

        bool inside = RoomTransition.Instance.CurrentRoom == room;
        if (inside && !wasInside)
        {
            for (int i = 0; i < urns.Length; i++)
            {
                urns[i].Restore();
            }

            if (shade != null)
            {
                shade.ResetVisit();
            }
        }

        wasInside = inside;
    }
}
