using UnityEngine;

/// <summary>
/// Pit volume under a floor gap. Falling in deals 1 damage and returns the
/// player to last safe ground. Recovery still happens while invincible.
/// </summary>
[DefaultExecutionOrder(100)]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(HazardVolume))]
public class PitHazard : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float pitWidth = 2.4f;
    [SerializeField] private float pitDepth = 2.8f;
    [Tooltip("World Y of the floor surface. The pit fill hangs below this line.")]
    [SerializeField] private float floorSurfaceY = -7.4f;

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
        HazardGreybox.BuildPitVisual(transform, pitWidth, pitDepth, 0);
        Transform visual = transform.Find("GreyboxPit");
        if (visual != null)
        {
            visual.localPosition = new Vector3(0f, floorSurfaceY - transform.position.y, 0f);
        }
    }

    private void FixedUpdate()
    {
        int count = zoneCollider.Overlap(filter, overlaps);
        for (int i = 0; i < count; i++)
        {
            HazardContact.Apply(overlaps[i], damage, transform.position);
        }
    }
}
