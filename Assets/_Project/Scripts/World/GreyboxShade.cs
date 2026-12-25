using UnityEngine;

/// <summary>
/// Still R03 silhouette. Breathing alpha only. Shows one flagged placeholder
/// line on first approach, then fades it. No collision, quest, or persistence.
/// </summary>
public class GreyboxShade : MonoBehaviour
{
    public const string PlaceholderLine = "[PLACEHOLDER LINE — Farouk to approve]";
    private const float ApproachRange = 3f;
    private const float LineHold = 4f;

    private SpriteRenderer[] parts;
    private Color[] bases;
    private TextMesh line;
    private MeshRenderer lineRenderer;
    private Transform player;
    private float lineTimer;
    private bool shownThisVisit;

    public bool LineVisible => lineTimer > 0f;
    public string LineText => line != null ? line.text : string.Empty;

    public void Configure(TextMesh label)
    {
        line = label;
        lineRenderer = label.GetComponent<MeshRenderer>();
        parts = GetComponentsInChildren<SpriteRenderer>();
        bases = new Color[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            bases[i] = parts[i].color;
        }

        SetLineAlpha(0f);
    }

    public void ResetVisit()
    {
        shownThisVisit = false;
        lineTimer = 0f;
        SetLineAlpha(0f);
    }

    private void Update()
    {
        Breathe();
        if (player == null)
        {
            GameObject found = GameObject.Find("Player");
            if (found != null)
            {
                player = found.transform;
            }
        }

        if (!shownThisVisit && player != null && Mathf.Abs(player.position.x - transform.position.x) <= ApproachRange)
        {
            shownThisVisit = true;
            lineTimer = LineHold;
            if (line != null)
            {
                line.text = PlaceholderLine;
            }
        }

        if (lineTimer > 0f)
        {
            lineTimer -= Time.deltaTime;
            float alpha = lineTimer > 0.6f ? 1f : Mathf.Clamp01(lineTimer / 0.6f);
            SetLineAlpha(alpha);
        }
    }

    private void Breathe()
    {
        float pulse = 0.72f + 0.18f * (0.5f + 0.5f * Mathf.Sin(Time.time * 1.4f));
        for (int i = 0; i < parts.Length; i++)
        {
            Color color = bases[i];
            color.a = bases[i].a * pulse;
            parts[i].color = color;
        }
    }

    private void SetLineAlpha(float alpha)
    {
        if (line == null)
        {
            return;
        }

        Color color = GreyboxDressing.GlyphColor;
        color.a = alpha;
        line.color = color;
        if (lineRenderer != null)
        {
            lineRenderer.enabled = alpha > 0.01f;
        }
    }
}
