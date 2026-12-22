using UnityEngine;

/// <summary>
/// Placeholder damage source for the Test Room. Hurts the player while they
/// overlap it; PlayerHealth's invincibility window turns that into one hit per
/// window instead of one hit per frame.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class DamageZone : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private readonly Collider2D[] overlaps = new Collider2D[8];
    private Collider2D zoneCollider;
    private ContactFilter2D filter;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void Awake()
    {
        zoneCollider = GetComponent<Collider2D>();
        filter = new ContactFilter2D();
        filter.NoFilter();
    }

    private void FixedUpdate()
    {
        // Poll overlap instead of using OnTriggerStay2D: a player standing still
        // goes to sleep and sleeping bodies stop sending Stay callbacks, which
        // would let them stand in the zone forever without being hurt.
        int count = zoneCollider.Overlap(filter, overlaps);
        for (int i = 0; i < count; i++)
        {
            PlayerHealth health = overlaps[i].GetComponentInParent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(damage);
            }
        }
    }
}
