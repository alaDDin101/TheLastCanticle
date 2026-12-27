using UnityEngine;

/// <summary>
/// Playtest exit: walking into ExitNext loads the next Tiled room.
/// </summary>
public class TiledExitNext : MonoBehaviour
{
    private TiledRoomPlaytest playtest;
    private float ignoreUntil;

    public void Bind(TiledRoomPlaytest owner)
    {
        playtest = owner;
        ignoreUntil = Time.time + 0.25f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (playtest == null || Time.time < ignoreUntil)
        {
            return;
        }

        if (other.GetComponentInParent<PlayerMovement>() == null)
        {
            return;
        }

        playtest.LoadNextFromExit();
    }
}
