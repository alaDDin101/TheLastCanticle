using UnityEngine;

public class DummyTarget : MonoBehaviour
{
    [SerializeField] private float flashDuration = 0.16f;
    [SerializeField] private float shakeDuration = 0.18f;
    [SerializeField] private float shakeAmount = 0.08f;
    [SerializeField] private float knockbackDistance = 0.12f;
    [SerializeField] private Color flashColor = Color.white;
    [Tooltip("When false, a landed hit still flashes/shakes but does not grant resource.")]
    [SerializeField] private bool grantsResource = true;

    private SpriteRenderer spriteRenderer;
    private Color baseColor;
    private Vector3 restPosition;
    private float flashTimer;
    private float shakeTimer;
    private int lastHitFacing;
    private int hitId;

    public int HitCount { get; private set; }
    public int LastHitId => hitId;
    public bool GrantsResource => grantsResource;

    /// <summary>Visual multiplier on the hit shake. 1 keeps the default shake.</summary>
    public float ShakeScale { get; set; } = 1f;
    public bool ExternalMovement { get; set; }


    /// <summary>Raised with the attacker's facing for each registered hit. Visual feedback only.</summary>
    public event System.Action<int> HitLanded;

    public void SetGrantsResource(bool grants)
    {
        grantsResource = grants;
    }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            // Greybox props are built from child quads; the first one flashes.
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (spriteRenderer != null)
        {
            baseColor = spriteRenderer.color;
        }

        restPosition = transform.position;
    }

    /// <summary>Returns true if the hit registered (false while still flashing from the last one).</summary>
    public bool ReceiveHit(int fromFacing)
    {
        // One swing can overlap for several frames; count a new flash as a new hit.
        if (flashTimer > 0f)
        {
            return false;
        }

        HitCount++;
        hitId++;
        lastHitFacing = fromFacing >= 0 ? 1 : -1;
        flashTimer = flashDuration;
        shakeTimer = shakeDuration;

        if (spriteRenderer != null)
        {
            spriteRenderer.color = flashColor;
        }

        HitLanded?.Invoke(lastHitFacing);
        return true;
    }

    private void Update()
    {
        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f && spriteRenderer != null)
            {
                spriteRenderer.color = baseColor;
            }
        }

        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.deltaTime;
            float fade = Mathf.Clamp01(shakeTimer / shakeDuration);
            float offsetX = Mathf.Sin(Time.time * 70f) * shakeAmount * ShakeScale * fade;
            float knockback = knockbackDistance * fade * lastHitFacing;
            if (!ExternalMovement)
            {
                transform.position = restPosition + new Vector3(offsetX + knockback, 0f, 0f);

                if (shakeTimer <= 0f)
                {
                    transform.position = restPosition;
                }
            }
        }
    }
}
