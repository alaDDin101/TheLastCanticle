using UnityEngine;

/// <summary>
/// Shared greybox-life template: colour language, sorting layers, and the
/// simple quad shapes every room uses for depth and mood. Nothing here adds
/// a solid collider; hit props only carry the trigger the attack looks for.
/// </summary>
public static class GreyboxDressing
{
    public const int FarOrder = -10;
    public const int MidOrder = -8;
    public const int ShaftOrder = -2;
    public const int PropOrder = 3;
    // Fog and light sit over the ground but under the player (5-6) and prompts (8).
    public const int AtmosphereOrder = 4;
    public const int ForegroundOrder = 7;

    public static readonly Color FarColor = new Color32(0x2D, 0x33, 0x3B, 0xFF);
    public static readonly Color MidColor = new Color32(0x1C, 0x1E, 0x22, 0xFF);
    public static readonly Color WaterColor = new Color32(0x3A, 0x4F, 0x4D, 0xFF);
    public static readonly Color FogColor = new Color(0x3A / 255f, 0x4F / 255f, 0x4D / 255f, 0.25f);
    public static readonly Color RustColor = new Color32(0x6B, 0x4C, 0x3A, 0xFF);
    public static readonly Color GlyphColor = new Color32(0xE0, 0xFB, 0xFC, 0xFF);
    public static readonly Color LightPoolColor = new Color(1f, 0.68f, 0.28f, 0.20f);
    public static readonly Color LightShaftColor = new Color(0xE0 / 255f, 0xFB / 255f, 0xFC / 255f, 0.10f);
    public static readonly Color StoneColor = new Color(0.40f, 0.45f, 0.50f, 1f);
    public static readonly Color DustColor = new Color(0.62f, 0.57f, 0.50f, 0.9f);
    public static readonly Color StrawColor = new Color(0.82f, 0.70f, 0.42f, 0.95f);

    private static Sprite sharedSprite;
    private static Material exactColorMaterial;

    /// <summary>
    /// Draws the renderer unlit, so the scene's warm global light cannot shift
    /// the colour language away from its exact values.
    /// </summary>
    public static void UseExactColor(SpriteRenderer renderer)
    {
        if (exactColorMaterial == null)
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                return;
            }

            exactColorMaterial = new Material(shader) { name = "GreyboxExactColor" };
        }

        renderer.sharedMaterial = exactColorMaterial;
    }

    /// <summary>One white sprite for all dressing, so quads can batch.</summary>
    public static Sprite SharedSprite
    {
        get
        {
            if (sharedSprite == null)
            {
                sharedSprite = HazardGreybox.WhiteSprite();
            }

            return sharedSprite;
        }
    }

    public static SpriteRenderer Shape(
        Transform parent,
        string name,
        Vector2 position,
        Vector2 size,
        Color color,
        int sortingOrder,
        float zRotation = 0f,
        bool exactColor = true)
    {
        GameObject quad = new GameObject(name);
        quad.transform.SetParent(parent, false);
        quad.transform.position = position;
        quad.transform.rotation = Quaternion.Euler(0f, 0f, zRotation);
        quad.transform.localScale = new Vector3(size.x, size.y, 1f);

        SpriteRenderer renderer = quad.AddComponent<SpriteRenderer>();
        renderer.sprite = SharedSprite;
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;
        if (exactColor)
        {
            UseExactColor(renderer);
        }

        return renderer;
    }

    /// <summary>Far row of arches. The broken bay loses its deck and half of its next pier.</summary>
    public static void AqueductRow(
        Transform parent,
        string name,
        float startX,
        float baseY,
        float span,
        int bays,
        float height,
        int brokenBay)
    {
        Transform row = Group(parent, name);
        float deckY = baseY + height;

        for (int i = 0; i <= bays; i++)
        {
            float pierHeight = i == brokenBay + 1 ? height * 0.55f : height;
            Shape(
                row,
                "Pier" + i,
                new Vector2(startX + span * i, baseY + pierHeight * 0.5f),
                new Vector2(0.7f, pierHeight),
                FarColor,
                FarOrder
            );
        }

        for (int i = 0; i < bays; i++)
        {
            float left = startX + span * i;
            if (i == brokenBay)
            {
                Shape(row, "DeckStub", new Vector2(left + span * 0.2f, deckY - 0.1f), new Vector2(span * 0.42f, 0.5f), FarColor, FarOrder, -9f);
                continue;
            }

            // Skip the haunch that would float over the snapped pier.
            Shape(row, "Deck" + i, new Vector2(left + span * 0.5f, deckY), new Vector2(span + 0.7f, 0.55f), FarColor, FarOrder);
            if (i != brokenBay + 1)
            {
                Shape(row, "HaunchL" + i, new Vector2(left + 0.65f, deckY - 0.65f), new Vector2(0.45f, 1.5f), FarColor, FarOrder, -40f);
            }

            Shape(row, "HaunchR" + i, new Vector2(left + span - 0.65f, deckY - 0.65f), new Vector2(0.45f, 1.5f), FarColor, FarOrder, 40f);
        }
    }

    private static int chainSerial;

    /// <summary>Chain drawn as alternating links, swaying slowly around its top anchor.</summary>
    public static void HangingChain(Transform parent, string name, Vector2 from, Vector2 to)
    {
        Transform chain = Group(parent, name);
        chain.position = from;
        Vector2 delta = to - from;
        int links = Mathf.Max(2, Mathf.RoundToInt(delta.magnitude / 0.34f));
        float angle = Vector2.SignedAngle(Vector2.up, delta);
        for (int i = 0; i < links; i++)
        {
            float width = i % 2 == 0 ? 0.2f : 0.09f;
            Vector2 local = delta * ((i + 0.5f) / links);
            Shape(chain, "Link" + i, from + local, new Vector2(width, 0.36f), MidColor, MidOrder + 1, angle);
        }

        int serial = chainSerial++;
        float period = 4.4f + (serial % 3) * 0.7f;
        float amplitude = 3.2f + (serial % 3) * 0.8f;
        chain.gameObject.AddComponent<GreyboxChainSway>().Configure(amplitude, period, serial * 1.3f);
    }

    public static void Pillar(Transform parent, string name, float x, float baseY, float height)
    {
        Transform pillar = Group(parent, name);
        Shape(pillar, "Shaft", new Vector2(x, baseY + height * 0.5f), new Vector2(0.75f, height), MidColor, MidOrder);
        Shape(pillar, "Cap", new Vector2(x, baseY + height), new Vector2(1.25f, 0.35f), MidColor, MidOrder);
        Shape(pillar, "Foot", new Vector2(x, baseY + 0.2f), new Vector2(1.15f, 0.4f), MidColor, MidOrder);
    }

    /// <summary>Winch post with a cog-like wheel, used around locked mechanisms.</summary>
    public static void ChainTensioner(Transform parent, string name, float x, float baseY, float height)
    {
        Transform tensioner = Group(parent, name);
        Vector2 hub = new Vector2(x, baseY + height);
        Shape(tensioner, "Post", new Vector2(x, baseY + height * 0.5f), new Vector2(0.38f, height), MidColor, MidOrder);
        Shape(tensioner, "WheelA", hub, new Vector2(1.3f, 1.3f), MidColor, MidOrder);
        Shape(tensioner, "WheelB", hub, new Vector2(1.3f, 1.3f), MidColor, MidOrder, 45f);
        Shape(tensioner, "Axle", hub, new Vector2(0.4f, 0.4f), FarColor, MidOrder + 1, 45f);
    }

    public static void LightPool(Transform parent, Vector2 center, Vector2 size)
    {
        Shape(parent, "LightPool", center, size, LightPoolColor, AtmosphereOrder);
    }

    public static void FogBand(Transform parent, Vector2 center, Vector2 size)
    {
        SpriteRenderer fog = Shape(parent, "FogBand", center, size, FogColor, AtmosphereOrder);
        float phase = center.x * 0.17f;
        fog.gameObject.AddComponent<GreyboxFogDrift>().Configure(0.75f, 12f, phase);
    }

    public static void WaterStrip(Transform parent, Vector2 center, Vector2 size, float strength)
    {
        Color color = WaterColor;
        color.a = Mathf.Clamp01(0.28f * strength);
        SpriteRenderer strip = Shape(parent, "WaterShimmer", center, size, color, AtmosphereOrder - 1);
        strip.gameObject.AddComponent<GreyboxWaterShimmer>().Configure(3.6f, center.x * 0.2f);
    }

    /// <summary>
    /// Foreground framing. Upper shards stay above the highest jump and lower
    /// ones stay inside the floor, so they can never cover the player.
    /// </summary>
    public static void EdgeShards(Transform parent, float minX, float maxX, float floorTop)
    {
        Transform shards = Group(parent, "ForegroundShards");
        float highY = floorTop + 8f;
        float lowY = floorTop - 0.95f;
        Shape(shards, "HighWest", new Vector2(minX + 0.9f, highY), new Vector2(0.55f, 2.3f), MidColor, ForegroundOrder, 38f);
        Shape(shards, "HighEast", new Vector2(maxX - 0.9f, highY), new Vector2(0.55f, 2.3f), MidColor, ForegroundOrder, -38f);
        Shape(shards, "LowWest", new Vector2(minX + 0.8f, lowY), new Vector2(2.2f, 0.5f), MidColor, ForegroundOrder, -8f);
        Shape(shards, "LowEast", new Vector2(maxX - 0.8f, lowY), new Vector2(2.2f, 0.5f), MidColor, ForegroundOrder, 8f);
    }

    /// <summary>Pale carved streak: one long stroke and two ticks.</summary>
    public static void Glyph(Transform parent, string name, Vector2 center, float height, int sortingOrder)
    {
        Transform glyph = Group(parent, name);
        Shape(glyph, "Stroke", center, new Vector2(height * 0.1f, height), GlyphColor, sortingOrder, -10f);
        Shape(glyph, "TickHigh", center + new Vector2(height * 0.12f, height * 0.2f), new Vector2(height * 0.3f, height * 0.08f), GlyphColor, sortingOrder, 28f);
        Shape(glyph, "TickLow", center + new Vector2(-height * 0.1f, -height * 0.16f), new Vector2(height * 0.24f, height * 0.08f), GlyphColor, sortingOrder, 28f);
        glyph.gameObject.AddComponent<GreyboxGlyphPulse>();
    }

    public static void Amphora(Transform parent, string name, float x, float baseY, float height)
    {
        Transform amphora = Group(parent, name);
        Shape(amphora, "Body", new Vector2(x, baseY + height * 0.36f), new Vector2(height * 0.52f, height * 0.6f), StoneColor * 0.75f + Color.black * 0.25f, 1);
        Shape(amphora, "Neck", new Vector2(x, baseY + height * 0.76f), new Vector2(height * 0.2f, height * 0.24f), StoneColor * 0.75f + Color.black * 0.25f, 1);
        Shape(amphora, "Lip", new Vector2(x, baseY + height * 0.92f), new Vector2(height * 0.36f, height * 0.1f), StoneColor * 0.75f + Color.black * 0.25f, 1);
    }

    /// <summary>
    /// Creates the empty root for a hit prop. Add shapes under it (the first
    /// one flashes), then call FinishHitProp.
    /// </summary>
    public static Transform BeginHitProp(Transform parent, string name, Vector2 position)
    {
        Transform prop = Group(parent, name);
        prop.position = position;
        return prop;
    }

    /// <summary>
    /// Makes the prop react to attacks through the existing dummy path with
    /// resource gain off. The collider is a trigger, so it never blocks.
    /// </summary>
    public static DummyTarget FinishHitProp(Transform prop, Vector2 hitSize, Color puffColor, Transform topplePivot = null)
    {
        BoxCollider2D box = prop.gameObject.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = hitSize;

        DummyTarget target = prop.gameObject.AddComponent<DummyTarget>();
        target.SetGrantsResource(false);
        prop.gameObject.AddComponent<GreyboxHitReaction>().Configure(target, puffColor, topplePivot);
        return target;
    }

    public static Transform Group(Transform parent, string name)
    {
        GameObject group = new GameObject(name);
        group.transform.SetParent(parent, false);
        return group.transform;
    }

    public static void AmbientMotes(Transform parent, Vector2 center, Vector2 size)
    {
        GameObject host = new GameObject("AshMotes");
        host.transform.SetParent(parent, false);
        host.transform.position = center;

        ParticleSystem particles = host.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particles.main;
        main.loop = true;
        main.playOnAwake = true;
        main.maxParticles = 60;
        main.startLifetime = 6f;
        main.startSpeed = 0.18f;
        main.startSize = 0.07f;
        main.startColor = new Color(GlyphColor.r, GlyphColor.g, GlyphColor.b, 0.45f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = -0.01f;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = 8f;

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(size.x, size.y, 0.1f);

        ParticleSystem.VelocityOverLifetimeModule velocity = particles.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.x = new ParticleSystem.MinMaxCurve(-0.12f, 0.12f);
        velocity.y = new ParticleSystem.MinMaxCurve(0.02f, 0.16f);
        velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);

        ParticleSystemRenderer renderer = host.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = ParticleMaterial();
        renderer.sortingOrder = 2;
    }

    public static void MoteTrail(Transform parent, Vector2 from, Vector2 to, int count)
    {
        Transform trail = Group(parent, "MemoryMoteTrail");
        count = Mathf.Clamp(count, 8, 12);
        for (int i = 0; i < count; i++)
        {
            float u = count == 1 ? 0f : i / (float)(count - 1);
            Vector2 point = Vector2.Lerp(from, to, u);
            point.y += Mathf.Sin(u * Mathf.PI) * 0.55f;
            SpriteRenderer mote = Shape(trail, "Mote" + i, point, Vector2.one * 0.11f, new Color(GlyphColor.r, GlyphColor.g, GlyphColor.b, 0.7f), 2);
            mote.gameObject.AddComponent<GreyboxMoteBob>().Configure(i * 0.7f);
        }
    }

    public static void BreakableUrn(Transform parent, string name, float x, float baseY)
    {
        Transform urn = BeginHitProp(parent, name, new Vector2(x, baseY + 0.42f));
        Color body = RustColor * 0.85f + MidColor * 0.15f;
        Shape(urn, "Body", new Vector2(x, baseY + 0.38f), new Vector2(0.42f, 0.52f), body, PropOrder);
        Shape(urn, "Neck", new Vector2(x, baseY + 0.7f), new Vector2(0.18f, 0.18f), body, PropOrder);
        Shape(urn, "Lip", new Vector2(x, baseY + 0.82f), new Vector2(0.3f, 0.08f), body, PropOrder);
        DummyTarget target = FinishHitProp(urn, new Vector2(0.5f, 0.85f), DustColor);
        urn.gameObject.AddComponent<GreyboxBreakable>().Configure(target);
    }

    public static void EdgeHighlight(Transform parent, Vector2 center, float width)
    {
        Shape(parent, "EdgeHighlight", center, new Vector2(width, 0.03f), new Color(0.38f, 0.42f, 0.43f, 0.4f), 2);
    }

    public static void Rubble(Transform parent, string name, Vector2 position, float scale, float rotation)
    {
        SpriteRenderer rock = Shape(parent, name, position, new Vector2(scale, scale * 0.7f), new Color(0.28f, 0.27f, 0.26f, 1f), 2, rotation);
        rock.sprite = HazardGreybox.TriangleSprite();
    }

    public static void Crack(Transform parent, string name, Vector2 position, float length, float rotation)
    {
        Shape(parent, name, position, new Vector2(length, 0.035f), new Color(0.08f, 0.08f, 0.09f, 0.8f), 2, rotation);
    }

    public static void Puddle(Transform parent, string name, Vector2 position, Vector2 size)
    {
        Color color = WaterColor;
        color.a = 0.35f;
        Shape(parent, name, position, size, color, 2);
    }

    public static void FinishRoomLife(Transform room, RoomArea area)
    {
        GreyboxRoomLife life = room.gameObject.AddComponent<GreyboxRoomLife>();
        life.Configure(area);
    }

    private static Material particleMaterial;

    private static Material ParticleMaterial()
    {
        if (particleMaterial == null)
        {
            Shader shader = Shader.Find("Sprites/Default");
            particleMaterial = new Material(shader != null ? shader : Shader.Find("Universal Render Pipeline/Particles/Unlit"));
            particleMaterial.name = "GreyboxMoteParticle";
            particleMaterial.mainTexture = SharedSprite.texture;
        }

        return particleMaterial;
    }
}
