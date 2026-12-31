using UnityEngine;

/// <summary>
/// Spike hazard for the Test Room. Touching the spikes deals 1 damage and
/// returns the player to last safe ground. Invincibility blocks extra damage
/// but never blocks recovery, so repeated touches cannot instantly kill.
/// </summary>
[DefaultExecutionOrder(100)]
[RequireComponent(typeof(Collider2D))]
public class DamageZone : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private bool allowPogo;
    public bool AllowPogo => allowPogo;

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
        zoneCollider.isTrigger = true;
        filter = ContactFilter2D.noFilter;

        if (GetComponent<HazardVolume>() == null)
        {
            gameObject.AddComponent<HazardVolume>();
        }

        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = allowPogo
                ? HazardGreybox.PogoSpikeColor
                : HazardGreybox.SpikeColor;
        }

        Vector2 size = zoneCollider.bounds.size;
        HazardGreybox.BuildSpikeTeeth(
                transform,
                Mathf.Max(1.4f, size.x),
                Mathf.Max(0.85f, size.y + 0.35f),
                5,
                allowPogo ? HazardGreybox.PogoSpikeColor : HazardGreybox.SpikeColor,
                allowPogo ? HazardGreybox.PogoSpikeBaseColor : HazardGreybox.SpikeBaseColor,
                allowPogo
            );
    }

    private void FixedUpdate()
    {
        // Poll overlap instead of using OnTriggerStay2D: a player standing still
        // goes to sleep and sleeping bodies stop sending Stay callbacks, which
        // would let them stand in the zone forever without being hurt.
        int count = zoneCollider.Overlap(filter, overlaps);
        for (int i = 0; i < count; i++)
        {
            HazardContact.Apply(overlaps[i], damage, transform.position, allowPogo);
        }
    }
}
