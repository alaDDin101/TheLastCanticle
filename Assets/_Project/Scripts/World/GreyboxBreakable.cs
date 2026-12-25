using UnityEngine;

/// <summary>
/// One-hit greybox urn. Uses the existing attack overlap through DummyTarget,
/// then hides. No resource, damage, or loot. Room re-entry restores it.
/// </summary>
public class GreyboxBreakable : MonoBehaviour
{
    private const int BurstCount = 10;
    private const float BurstLife = 0.45f;

    private readonly Transform[] motes = new Transform[BurstCount];
    private readonly SpriteRenderer[] moteRenderers = new SpriteRenderer[BurstCount];
    private DummyTarget target;
    private Collider2D hitCollider;
    private GameObject[] pieces;
    private float burstTimer;
    private bool broken;

    public bool IsBroken => broken;

    public void Configure(DummyTarget dummy)
    {
        target = dummy;
        hitCollider = GetComponent<Collider2D>();
        pieces = new GameObject[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            pieces[i] = transform.GetChild(i).gameObject;
        }

        for (int i = 0; i < BurstCount; i++)
        {
            SpriteRenderer mote = GreyboxDressing.Shape(
                transform,
                "Shard" + i,
                transform.position,
                Vector2.one * 0.12f,
                GreyboxDressing.GlyphColor,
                GreyboxDressing.PropOrder + 1
            );
            mote.enabled = false;
            motes[i] = mote.transform;
            moteRenderers[i] = mote;
        }

        target.HitLanded += OnHit;
    }

    private void OnDestroy()
    {
        if (target != null)
        {
            target.HitLanded -= OnHit;
        }
    }

    public void Restore()
    {
        broken = false;
        burstTimer = 0f;
        if (hitCollider != null)
        {
            hitCollider.enabled = true;
        }

        if (target != null)
        {
            target.enabled = true;
        }

        for (int i = 0; i < pieces.Length; i++)
        {
            if (pieces[i] != null)
            {
                pieces[i].SetActive(true);
            }
        }

        for (int i = 0; i < BurstCount; i++)
        {
            moteRenderers[i].enabled = false;
        }
    }

    private void OnHit(int facing)
    {
        if (broken)
        {
            return;
        }

        broken = true;
        if (hitCollider != null)
        {
            hitCollider.enabled = false;
        }

        target.enabled = false;
        for (int i = 0; i < pieces.Length; i++)
        {
            if (pieces[i] != null)
            {
                pieces[i].SetActive(false);
            }
        }

        burstTimer = BurstLife;
        for (int i = 0; i < BurstCount; i++)
        {
            moteRenderers[i].enabled = true;
            moteRenderers[i].color = GreyboxDressing.GlyphColor;
            motes[i].localPosition = Vector3.zero;
        }

        PlaceholderAudio.Play(PlaceholderAudio.UrnBreak, 0.16f);
    }

    private void Update()
    {
        if (burstTimer <= 0f)
        {
            return;
        }

        burstTimer -= Time.deltaTime;
        float progress = 1f - Mathf.Clamp01(burstTimer / BurstLife);
        for (int i = 0; i < BurstCount; i++)
        {
            float angle = (i / (float)BurstCount) * Mathf.PI * 2f;
            Vector3 dir = new Vector3(Mathf.Cos(angle), 0.35f + Mathf.Sin(angle) * 0.65f, 0f);
            motes[i].localPosition = dir * (0.15f + progress * 0.7f);
            Color color = GreyboxDressing.GlyphColor;
            color.a = 1f - progress;
            moteRenderers[i].color = color;
            moteRenderers[i].enabled = burstTimer > 0f;
        }
    }
}
