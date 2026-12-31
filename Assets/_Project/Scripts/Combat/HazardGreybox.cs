using UnityEngine;

/// <summary>
/// Builds readable greybox hazard shapes at runtime: red spike teeth and a
/// dark pit with an orange rim. No authored hazard art is required.
/// </summary>
public static class HazardGreybox
{
    public static Color SpikeColor => new Color(0.92f, 0.12f, 0.1f, 1f);
    public static Color SpikeBaseColor => new Color(0.45f, 0.05f, 0.04f, 1f);
    public static Color PogoSpikeColor => new Color(0.15f, 0.85f, 0.3f, 1f);
    public static Color PogoSpikeBaseColor => new Color(0.04f, 0.4f, 0.12f, 1f);
    public static Color PitFillColor => new Color(0.04f, 0.03f, 0.05f, 1f);
    public static Color PitRimColor => new Color(1f, 0.45f, 0.08f, 1f);

    public static Sprite WhiteSprite()
    {
        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        texture.filterMode = FilterMode.Point;
        return Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
    }

    public static Sprite TriangleSprite()
    {
        const int size = 16;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color clear = new Color(0f, 0f, 0f, 0f);
        for (int y = 0; y < size; y++)
        {
            float t = y / (float)(size - 1);
            float halfWidth = (1f - t) * 0.5f;
            for (int x = 0; x < size; x++)
            {
                float u = (x + 0.5f) / size - 0.5f;
                texture.SetPixel(x, y, Mathf.Abs(u) <= halfWidth ? Color.white : clear);
            }
        }

        texture.Apply();
        texture.filterMode = FilterMode.Point;
        return Sprite.Create(
            texture,
            new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0f),
            size
        );
    }

    public static SpriteRenderer AddQuad(
        Transform parent,
        string name,
        Vector3 localPosition,
        Vector3 localScale,
        Color color,
        int sortingOrder)
    {
        GameObject quad = new GameObject(name);
        quad.transform.SetParent(parent, false);
        quad.transform.localPosition = localPosition;
        quad.transform.localScale = localScale;

        SpriteRenderer renderer = quad.AddComponent<SpriteRenderer>();
        renderer.sprite = WhiteSprite();
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;
        return renderer;
    }

    public static void BuildSpikeTeeth(Transform parent, float width, float height, int sortingOrder, Color toothColor, Color baseColor, bool allowPogo)
    {
        if (parent.Find("GreyboxSpikes") != null)
        {
            return;
        }

        GameObject root = new GameObject("GreyboxSpikes");
        root.transform.SetParent(parent, false);

        AddQuad(
            root.transform,
            "SpikeBase",
            new Vector3(0f, -height * 0.42f, 0f),
            new Vector3(width, height * (allowPogo ? 0.3f : 0.16f), 1f),
            baseColor,
            sortingOrder
        );

        int teeth = allowPogo
            ? Mathf.Max(3, Mathf.RoundToInt(width / 0.55f))
            : Mathf.Max(4, Mathf.RoundToInt(width / 0.28f));
        float startX = -width * 0.5f + width / (teeth * 2f);
        float step = width / teeth;
        for (int i = 0; i < teeth; i++)
        {
            float toothX = startX + step * i;
            float toothHeight = allowPogo
                ? height * 0.62f
                : height * (i % 2 == 0 ? 1.05f : 0.82f);

            GameObject tooth = new GameObject("SpikeTooth_" + i);
            tooth.transform.SetParent(root.transform, false);
            tooth.transform.localPosition = new Vector3(toothX, -height * 0.32f, 0f);
            tooth.transform.localScale = new Vector3(
                step * (allowPogo ? 0.95f : 0.55f),
                toothHeight,
                1f
            );
            if (!allowPogo)
            {
                tooth.transform.localRotation = Quaternion.Euler(0f, 0f, i % 2 == 0 ? 7f : -7f);
            }

            SpriteRenderer renderer = tooth.AddComponent<SpriteRenderer>();
            renderer.sprite = TriangleSprite();
            renderer.color = toothColor;
            renderer.sortingOrder = sortingOrder + 1;

            if (allowPogo)
            {
                AddQuad(
                    root.transform,
                    "PogoCap_" + i,
                    new Vector3(toothX, -height * 0.32f + toothHeight, 0f),
                    new Vector3(step * 0.98f, 0.14f, 1f),
                    Color.Lerp(toothColor, Color.white, 0.35f),
                    sortingOrder + 2
                );
            }
        }
    }
    public static void BuildPitVisual(Transform parent, float width, float depth, int sortingOrder)
    {
        if (parent.Find("GreyboxPit") != null)
        {
            return;
        }

        GameObject root = new GameObject("GreyboxPit");
        root.transform.SetParent(parent, false);

        AddQuad(
            root.transform,
            "PitFill",
            new Vector3(0f, -depth * 0.5f, 0f),
            new Vector3(width, depth, 1f),
            PitFillColor,
            sortingOrder
        );
        AddQuad(
            root.transform,
            "PitInnerDark",
            new Vector3(0f, -depth * 0.46f, 0f),
            new Vector3(width * 0.82f, depth * 0.78f, 1f),
            new Color(0.01f, 0.01f, 0.02f, 1f),
            sortingOrder + 1
        );

        float rimWidth = 0.16f;
        AddQuad(
            root.transform,
            "PitRimLeft",
            new Vector3(-width * 0.5f, -0.02f, 0f),
            new Vector3(rimWidth, 0.22f, 1f),
            PitRimColor,
            sortingOrder + 2
        );
        AddQuad(
            root.transform,
            "PitRimRight",
            new Vector3(width * 0.5f, -0.02f, 0f),
            new Vector3(rimWidth, 0.22f, 1f),
            PitRimColor,
            sortingOrder + 2
        );

        AddQuad(
            root.transform,
            "PitLipLeft",
            new Vector3(-width * 0.5f - 0.22f, 0.03f, 0f),
            new Vector3(0.55f, 0.12f, 1f),
            PitRimColor,
            sortingOrder + 2
        );
        AddQuad(
            root.transform,
            "PitLipRight",
            new Vector3(width * 0.5f + 0.22f, 0.03f, 0f),
            new Vector3(0.55f, 0.12f, 1f),
            PitRimColor,
            sortingOrder + 2
        );

        int chevrons = Mathf.Max(2, Mathf.RoundToInt(width / 0.8f));
        float chevronStep = width / chevrons;
        for (int i = 0; i < chevrons; i++)
        {
            GameObject chevron = new GameObject("PitChevron_" + i);
            chevron.transform.SetParent(root.transform, false);
            chevron.transform.localPosition = new Vector3(
                -width * 0.5f + chevronStep * (i + 0.5f),
                -0.18f,
                0f
            );
            chevron.transform.localScale = new Vector3(0.34f, 0.34f, 1f);
            chevron.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);

            SpriteRenderer renderer = chevron.AddComponent<SpriteRenderer>();
            renderer.sprite = TriangleSprite();
            renderer.color = PitRimColor;
            renderer.sortingOrder = sortingOrder + 3;
        }

        AddQuad(root.transform, "PitEmber_0", new Vector3(-width * 0.28f, -depth * 0.72f, 0f), new Vector3(0.1f, 0.1f, 1f), PitRimColor, sortingOrder + 3);
        AddQuad(root.transform, "PitEmber_1", new Vector3(width * 0.12f, -depth * 0.84f, 0f), new Vector3(0.08f, 0.08f, 1f), PitRimColor, sortingOrder + 3);
        AddQuad(root.transform, "PitEmber_2", new Vector3(width * 0.32f, -depth * 0.62f, 0f), new Vector3(0.07f, 0.07f, 1f), PitRimColor, sortingOrder + 3);
    }
}
