using UnityEngine;

/// <summary>
/// Makes the "Hazards" layer of a Tiled map hurt the player. Touching it deals
/// damage and returns the player to last safe ground, the same as spikes and pits.
/// TiledHazardImporter adds this and its trigger boxes when a map is imported.
/// </summary>
[DefaultExecutionOrder(100)]
[RequireComponent(typeof(HazardVolume))]
public class TiledHazardLayer : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private readonly Collider2D[] overlaps = new Collider2D[8];
    private Collider2D[] zones;
    private ContactFilter2D filter;

    private void Awake()
    {
        zones = GetComponents<Collider2D>();
        filter = ContactFilter2D.noFilter;
    }

    private void FixedUpdate()
    {
        // Poll overlap instead of using OnTriggerStay2D: a player standing still
        // goes to sleep and sleeping bodies stop sending Stay callbacks.
        for (int z = 0; z < zones.Length; z++)
        {
            int count = zones[z].Overlap(filter, overlaps);
            for (int i = 0; i < count; i++)
            {
                HazardContact.Apply(overlaps[i], damage);
            }
        }
    }
}
