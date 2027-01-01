using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Top-left player HUD: a row of hearts for current/max health and, underneath,
/// a resource bar with the exact "current / max" number and a tick marking the heal cost.
///
/// The UI is built in code so the scene only needs this one component. Sprites are
/// assigned in the Inspector; every size and colour below is tunable.
/// </summary>
public class PlayerHud : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] private Sprite heartFull;
    [SerializeField] private Sprite heartEmpty;
    [SerializeField] private Sprite resourceIcon;

    [Header("Layout (reference 1920x1080)")]
    [SerializeField] private Vector2 margin = new Vector2(36f, 36f);
    [SerializeField] private float padding = 18f;
    [SerializeField] private float heartSize = 46f;
    [SerializeField] private float heartSpacing = 8f;
    [SerializeField] private float barWidth = 250f;
    [SerializeField] private float barHeight = 20f;

    [Header("Colours")]
    [SerializeField] private Color frameColor = new Color(0.78f, 0.60f, 0.27f, 0.95f);
    [SerializeField] private Color panelColor = new Color(0.06f, 0.045f, 0.085f, 0.85f);
    [SerializeField] private Color barTrackColor = new Color(0.13f, 0.10f, 0.15f, 1f);
    [SerializeField] private Color barFillColor = new Color(0.93f, 0.66f, 0.24f, 1f);
    [SerializeField] private Color barReadyColor = new Color(1f, 0.88f, 0.45f, 1f);
    [SerializeField] private Color textColor = new Color(0.95f, 0.91f, 0.82f, 1f);

    [Header("Motion")]
    [SerializeField] private float barSmoothing = 9f;
    [SerializeField] private float heartPunchDuration = 0.3f;

    private PlayerHealth health;
    private PlayerHeal heal;
    private Image[] hearts = new Image[0];
    private float[] heartPunch = new float[0];
    private RectTransform heartsRow;
    private RectTransform barFill;
    private Image barFillImage;
    private RectTransform costTick;
    private Text resourceText;
    private Text currencyText;
    private Font font;
    private float shownFraction;
    private int lastHealth = -1;

    private void Start()
    {
        health = FindAnyObjectByType<PlayerHealth>();
        heal = FindAnyObjectByType<PlayerHeal>();
        if (health == null)
        {
            enabled = false;
            return;
        }

        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        BuildUi();

        health.HealthChanged += OnHealthChanged;
        if (heal != null)
        {
            heal.ResourceChanged += OnResourceChanged;
        }

        lastHealth = health.CurrentHealth;
        RefreshHearts(false);
        RefreshResourceText();
        shownFraction = ResourceFraction();
        ApplyBar();
    }

    private void OnDestroy()
    {
        if (health != null)
        {
            health.HealthChanged -= OnHealthChanged;
        }

        if (heal != null)
        {
            heal.ResourceChanged -= OnResourceChanged;
        }
    }

    private void Update()
    {
        // Smoothly chase the real resource value so gains and spends read clearly.
        float target = ResourceFraction();
        shownFraction = Mathf.MoveTowards(
            shownFraction,
            target,
            Time.unscaledDeltaTime * barSmoothing * Mathf.Max(0.15f, Mathf.Abs(target - shownFraction) * 3f));
        ApplyBar();
        if (currencyText != null)
        {
            currencyText.text = "Currency  " + SaveService.Current.currency;
        }
        for (int i = 0; i < hearts.Length; i++)
        {
            if (heartPunch[i] > 0f)
            {
                heartPunch[i] = Mathf.Max(0f, heartPunch[i] - Time.unscaledDeltaTime);
                float t = heartPunch[i] / heartPunchDuration;
                hearts[i].rectTransform.localScale = Vector3.one * (1f + 0.35f * Mathf.Sin(t * Mathf.PI));
            }
            else if (hearts[i].rectTransform.localScale != Vector3.one)
            {
                hearts[i].rectTransform.localScale = Vector3.one;
            }
        }
    }

    private void OnHealthChanged(int current, int max)
    {
        if (max != hearts.Length)
        {
            RebuildHearts(max);
        }

        // Punch every heart that just changed state (lost or regained).
        int low = Mathf.Min(lastHealth, current);
        int high = Mathf.Max(lastHealth, current);
        for (int i = low; i < high && i < heartPunch.Length; i++)
        {
            heartPunch[i] = heartPunchDuration;
        }

        lastHealth = current;
        RefreshHearts(true);
    }

    private void OnResourceChanged(int current, int max)
    {
        RefreshResourceText();
    }

    private float ResourceFraction()
    {
        if (heal == null || heal.MaxResource <= 0)
        {
            return 0f;
        }

        return Mathf.Clamp01((float)heal.Resource / heal.MaxResource);
    }

    private void ApplyBar()
    {
        if (barFill == null)
        {
            return;
        }

        barFill.anchorMax = new Vector2(shownFraction, 1f);

        bool ready = heal != null && heal.Resource >= heal.HealCost;
        Color fill = barFillColor;
        if (ready)
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 5f);
            fill = Color.Lerp(barFillColor, barReadyColor, 0.5f + 0.5f * pulse);
        }

        barFillImage.color = fill;
        resourceText.color = ready ? barReadyColor : textColor;
    }

    private void RefreshHearts(bool animate)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].sprite = i < health.CurrentHealth ? heartFull : heartEmpty;
        }
    }

    private void RefreshResourceText()
    {
        if (resourceText == null || heal == null)
        {
            return;
        }

        resourceText.text = heal.Resource + " / " + heal.MaxResource;
    }

    // ------------------------------------------------------------------ building

    private void BuildUi()
    {
        GameObject canvasObject = new GameObject("HUD Canvas");
        canvasObject.transform.SetParent(transform, false);
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        int maxHealth = health.MaxHealth;
        float heartsWidth = maxHealth * heartSize + Mathf.Max(0, maxHealth - 1) * heartSpacing;
        float rowWidth = 30f + 10f + barWidth + 12f + 96f;
        float contentWidth = Mathf.Max(heartsWidth, rowWidth);
        float panelWidth = padding * 2f + contentWidth;
        float panelHeight = padding * 2f + heartSize + 14f + 30f + 34f;

        RectTransform frame = NewRect("Frame", canvasObject.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(margin.x, -margin.y), new Vector2(panelWidth + 6f, panelHeight + 6f));
        NewImage(frame, frameColor);

        RectTransform panel = NewRect("Panel", frame, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        panel.offsetMin = new Vector2(3f, 3f);
        panel.offsetMax = new Vector2(-3f, -3f);
        NewImage(panel, panelColor);

        // Thin inner accent line along the top edge.
        RectTransform accent = NewRect("Accent", panel, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -4f), new Vector2(-12f, 2f));
        NewImage(accent, new Color(frameColor.r, frameColor.g, frameColor.b, 0.35f));

        heartsRow = NewRect("Hearts", panel, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(padding, -padding), new Vector2(heartsWidth, heartSize));
        RebuildHearts(maxHealth);

        float rowY = -(padding + heartSize + 14f);
        RectTransform icon = NewRect("ResourceIcon", panel, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(padding, rowY), new Vector2(30f, 30f));
        Image iconImage = NewImage(icon, Color.white);
        iconImage.sprite = resourceIcon;
        iconImage.preserveAspect = true;

        float barX = padding + 30f + 10f;
        RectTransform trackBorder = NewRect("BarBorder", panel, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(barX, rowY - (30f - barHeight) * 0.5f), new Vector2(barWidth, barHeight));
        NewImage(trackBorder, new Color(frameColor.r, frameColor.g, frameColor.b, 0.6f));

        RectTransform track = NewRect("BarTrack", trackBorder, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        track.offsetMin = new Vector2(2f, 2f);
        track.offsetMax = new Vector2(-2f, -2f);
        NewImage(track, barTrackColor);

        barFill = NewRect("BarFill", track, Vector2.zero, new Vector2(0f, 1f), new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero);
        barFill.offsetMin = Vector2.zero;
        barFill.offsetMax = Vector2.zero;
        barFillImage = NewImage(barFill, barFillColor);

        // Tick showing how much resource one heal costs.
        float costFraction = heal != null && heal.MaxResource > 0 ? (float)heal.HealCost / heal.MaxResource : 0.5f;
        costTick = NewRect("CostTick", track, new Vector2(costFraction, 0f), new Vector2(costFraction, 1f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(2f, 0f));
        NewImage(costTick, new Color(1f, 1f, 1f, 0.75f));

        RectTransform textRect = NewRect("ResourceText", panel, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(barX + barWidth + 12f, rowY), new Vector2(96f, 30f));
        resourceText = textRect.gameObject.AddComponent<Text>();
        resourceText.font = font;
        resourceText.fontSize = 22;
        resourceText.fontStyle = FontStyle.Bold;
        resourceText.alignment = TextAnchor.MiddleLeft;
        resourceText.horizontalOverflow = HorizontalWrapMode.Overflow;
        resourceText.color = textColor;
        Outline outline = textRect.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);

        RectTransform currencyRect = NewRect("CurrencyText", panel,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(padding, rowY - 34f), new Vector2(260f, 30f));
        currencyText = currencyRect.gameObject.AddComponent<Text>();
        currencyText.font = font;
        currencyText.fontSize = 22;
        currencyText.fontStyle = FontStyle.Bold;
        currencyText.alignment = TextAnchor.MiddleLeft;
        currencyText.color = textColor;
        currencyText.text = "Currency  0";
    }

    private void RebuildHearts(int count)
    {
        for (int i = heartsRow.childCount - 1; i >= 0; i--)
        {
            Destroy(heartsRow.GetChild(i).gameObject);
        }

        hearts = new Image[count];
        heartPunch = new float[count];
        for (int i = 0; i < count; i++)
        {
            RectTransform rect = NewRect("Heart" + (i + 1), heartsRow, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(i * (heartSize + heartSpacing), 0f), new Vector2(heartSize, heartSize));
            Image image = NewImage(rect, Color.white);
            image.sprite = heartFull;
            image.preserveAspect = true;
            hearts[i] = image;
        }
    }

    private static RectTransform NewRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static Image NewImage(RectTransform rect, Color color)
    {
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }
}
