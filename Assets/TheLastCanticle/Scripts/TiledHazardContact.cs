using UnityEngine;

/// <summary>
/// Trigger contact for Tiled Hazards tiles. Uses the same recover path as spikes.
/// </summary>
public class TiledHazardContact : MonoBehaviour
{
    private void OnTriggerStay2D(Collider2D other)
    {
        HazardContact.Apply(other, 1);
    }
}
