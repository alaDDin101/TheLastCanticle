using UnityEngine;

/// <summary>
/// Visual-only reaction for greybox hit props: puff quads on every hit and,
/// when a pivot is given, a growing shake with a topple on every fifth hit.
/// Never touches health, resource, colliders, or saved state.
/// </summary>
public class GreyboxHitReaction : MonoBehaviour
{
    private const int HitsPerTopple = 5;
    private const int PuffCount = 5;
    private const float PuffDuration = 0.35f;
    private const float PuffDistance = 0.75f;
    private const float PuffSize = 0.24f;
    private const float ShakeGrowth = 0.45f;
    private const float ToppleAngle = 82f;
    private const float FallTime = 0.18f;
    private const float DownTime = 0.35f;
    private const float RiseTime = 0.35f;

    private readonly SpriteRenderer[] puffs = new SpriteRenderer[PuffCount];
    private DummyTarget target;
    private Transform topplePivot;
    private Color puffColor;
    private float puffTimer;
    private float toppleClock = -1f;
    private int hitFacing = 1;
    private int toppleFacing = 1;
    private Vector3 pivotRest;
    private float bodyHalfWidth;

    public int ToppleCount { get; private set; }
    public bool IsToppled => toppleClock >= 0f;

    public void Configure(DummyTarget dummy, Color color, Transform pivot)
    {
        target = dummy;
        puffColor = color;
        topplePivot = pivot;
        if (pivot != null)
        {
            pivotRest = pivot.localPosition;
            bodyHalfWidth = pivot.childCount > 0 ? pivot.GetChild(0).localScale.x * 0.5f : 0f;
        }

        for (int i = 0; i < PuffCount; i++)
        {
            puffs[i] = GreyboxDressing.Shape(
                transform,
                "Puff" + i,
                transform.position,
                Vector2.one * PuffSize,
                color,
                GreyboxDressing.AtmosphereOrder
            );
            puffs[i].enabled = false;
        }

        target.HitLanded += OnHitLanded;
    }

    private void OnDestroy()
    {
        if (target != null)
        {
            target.HitLanded -= OnHitLanded;
        }
    }

    private void OnHitLanded(int facing)
    {
        hitFacing = facing;
        puffTimer = PuffDuration;
        PlaceholderAudio.Play(PlaceholderAudio.Hit, 0.14f);

        if (topplePivot == null)
        {
            return;
        }

        target.ShakeScale = 1f + ShakeGrowth * ((target.HitCount - 1) % HitsPerTopple);
        if (target.HitCount % HitsPerTopple == 0)
        {
            ToppleCount++;
            toppleClock = 0f;
            toppleFacing = facing;
        }
    }

    private void Update()
    {
        UpdatePuffs();
        UpdateTopple();
    }

    private void UpdatePuffs()
    {
        if (puffTimer <= 0f)
        {
            return;
        }

        puffTimer -= Time.deltaTime;
        float progress = 1f - Mathf.Clamp01(puffTimer / PuffDuration);
        for (int i = 0; i < PuffCount; i++)
        {
            // Fan out away from the attacker, slightly upward.
            float angle = Mathf.Lerp(-20f, 80f, i / (PuffCount - 1f)) * Mathf.Deg2Rad;
            Vector3 direction = new Vector3(Mathf.Cos(angle) * hitFacing, Mathf.Sin(angle), 0f);
            Transform puff = puffs[i].transform;
            puff.localPosition = direction * (PuffDistance * (0.25f + 0.75f * progress));
            puff.localRotation = Quaternion.Euler(0f, 0f, 45f + 90f * progress);
            puff.localScale = Vector3.one * (PuffSize * (1f + progress));

            Color color = puffColor;
            color.a *= 1f - progress;
            puffs[i].color = color;
            puffs[i].enabled = puffTimer > 0f;
        }
    }

    private void UpdateTopple()
    {
        if (toppleClock < 0f)
        {
            return;
        }

        toppleClock += Time.deltaTime;
        float lean;
        if (toppleClock < FallTime)
        {
            lean = toppleClock / FallTime;
        }
        else if (toppleClock < FallTime + DownTime)
        {
            lean = 1f;
        }
        else
        {
            lean = 1f - Mathf.Clamp01((toppleClock - FallTime - DownTime) / RiseTime);
        }

        float angle = ToppleAngle * lean;
        topplePivot.localRotation = Quaternion.Euler(0f, 0f, -angle * toppleFacing);
        // Lift by the half width that would otherwise swing below the floor.
        topplePivot.localPosition = pivotRest + Vector3.up * (Mathf.Sin(angle * Mathf.Deg2Rad) * bodyHalfWidth);
        if (toppleClock >= FallTime + DownTime + RiseTime)
        {
            topplePivot.localRotation = Quaternion.identity;
            topplePivot.localPosition = pivotRest;
            toppleClock = -1f;
        }
    }
}
