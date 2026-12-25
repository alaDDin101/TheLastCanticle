using UnityEngine;

/// <summary>Slow visual motion for greybox dressing. No colliders, no gameplay state.</summary>
public class GreyboxChainSway : MonoBehaviour
{
    private Quaternion rest;
    private float amplitude;
    private float period;
    private float phase;

    public void Configure(float swayDegrees, float swayPeriod, float swayPhase)
    {
        rest = transform.localRotation;
        amplitude = swayDegrees;
        period = swayPeriod;
        phase = swayPhase;
    }

    private void Update()
    {
        float angle = Mathf.Sin((Time.time / period) * Mathf.PI * 2f + phase) * amplitude;
        transform.localRotation = rest * Quaternion.Euler(0f, 0f, angle);
    }
}

public class GreyboxFogDrift : MonoBehaviour
{
    private Vector3 rest;
    private float amplitude;
    private float period;
    private float phase;

    public void Configure(float drift, float driftPeriod, float driftPhase)
    {
        rest = transform.position;
        amplitude = drift;
        period = driftPeriod;
        phase = driftPhase;
    }

    private void Update()
    {
        float x = Mathf.Sin((Time.time / period) * Mathf.PI * 2f + phase) * amplitude;
        transform.position = rest + new Vector3(x, 0f, 0f);
    }
}

public class GreyboxWaterShimmer : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Color baseColor;
    private float period;
    private float phase;

    public void Configure(float shimmerPeriod, float shimmerPhase)
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseColor = spriteRenderer.color;
        period = shimmerPeriod;
        phase = shimmerPhase;
    }

    private void Update()
    {
        float wave = 0.5f + 0.5f * Mathf.Sin((Time.time / period) * Mathf.PI * 2f + phase);
        Color color = baseColor;
        color.a = Mathf.Lerp(baseColor.a * 0.45f, baseColor.a, wave);
        spriteRenderer.color = color;
    }
}

public class GreyboxGlyphPulse : MonoBehaviour
{
    private SpriteRenderer[] renderers;
    private Color[] bases;

    private void Awake()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
        bases = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            bases[i] = renderers[i].color;
        }
    }

    private void Update()
    {
        float alpha = Mathf.Lerp(0.55f, 1f, 0.5f + 0.5f * Mathf.Sin(Time.time * (Mathf.PI * 2f / 3f)));
        for (int i = 0; i < renderers.Length; i++)
        {
            Color color = bases[i];
            color.a = bases[i].a * alpha;
            renderers[i].color = color;
        }
    }
}

public class GreyboxMoteBob : MonoBehaviour
{
    private Vector3 rest;
    private float phase;
    private SpriteRenderer spriteRenderer;
    private Color baseColor;

    public void Configure(float bobPhase)
    {
        rest = transform.position;
        phase = bobPhase;
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseColor = spriteRenderer.color;
    }

    private void Update()
    {
        float wave = Mathf.Sin(Time.time * 1.6f + phase);
        transform.position = rest + new Vector3(0f, wave * 0.12f, 0f);
        Color color = baseColor;
        color.a = Mathf.Lerp(0.35f, 0.9f, 0.5f + 0.5f * wave);
        spriteRenderer.color = color;
    }
}
