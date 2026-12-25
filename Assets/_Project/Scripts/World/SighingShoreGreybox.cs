using UnityEngine;

/// <summary>
/// Greybox R01-R03 for The Sighing Shore. Later rooms can extend this
/// same scene builder. Layout teaches move, jump, then attack.
/// Solid geometry is dark charcoal; blue-grey is background only.
/// </summary>
public static class SighingShoreGreybox
{
    public const float FloorCenterY = -8f;
    public const float FloorHeight = 1.2f;
    public const float FloorTop = -7.4f;
    public const float FloorBottom = -8.6f;
    public const float PlayerSpawnY = -6.62f;
    public const float JumpApex = 2.85f;
    public const float HubLedgeRise = 4.5f;

    public static readonly Color SolidColor = new Color(0.16f, 0.15f, 0.15f, 1f);
    public static readonly Color StepColor = new Color(0.24f, 0.22f, 0.21f, 1f);
    public static readonly Color CatchColor = new Color(0.20f, 0.19f, 0.18f, 1f);
    public static readonly Color WallColor = new Color(0.11f, 0.10f, 0.11f, 1f);
    public static readonly Color BackgroundColor = GreyboxDressing.FarColor;
    public static readonly Color LakeColor = GreyboxDressing.WaterColor;
    public static readonly Color AqueductColor = GreyboxDressing.FarColor;
    public static readonly Color AqueductHollow = GreyboxDressing.MidColor;
    public static readonly Color DirgeRecessColor = new Color(0.32f, 0.40f, 0.46f, 1f);
    public static readonly Color DoorColor = new Color(1f, 0.5f, 0.1f, 1f);
    public static readonly Color DummyColor = new Color(0.75f, 0.28f, 0.32f, 1f);
    public static readonly Color DirgeColor = new Color(0.58f, 0.62f, 0.66f, 1f);
    public static readonly Color DirgeBand = new Color(0.46f, 0.52f, 0.58f, 1f);
    public static readonly Color LedgeColor = new Color(0.22f, 0.21f, 0.20f, 1f);
    public static readonly Color MarkerColor = new Color(0.90f, 0.86f, 0.72f, 1f);
    public static readonly Color BridgeColor = GreyboxDressing.RustColor;
    public static readonly Color ChainColor = GreyboxDressing.RustColor;

    public struct BuiltRooms
    {
        public RoomArea R01;
        public RoomArea R02;
        public RoomArea R03;
        public Transform SpawnR01;
        public Transform SpawnR02FromR01;
        public Transform SpawnR02FromR03;
        public Transform SpawnR03FromR02;
        public Transform ArrivalR01FromR02;
        public DummyTarget Dummy;
        public Transform HubLedge;
        public Transform Drawbridge;
        public Transform Chasm;
    }

    public static BuiltRooms Build(Transform parent)
    {
        BuiltRooms built = new BuiltRooms();

        built.R01 = CreateRoom(
            parent,
            "R01_DesolateBank",
            new Vector2(-22f, FloorBottom),
            new Vector2(-1f, 3.4f),
            new Vector3(-20f, PlayerSpawnY, 0f),
            -11f
        );
        built.R02 = CreateRoom(
            parent,
            "R02_TidalPassage",
            new Vector2(0f, FloorBottom),
            new Vector2(23f, 5.4f),
            new Vector3(2.5f, PlayerSpawnY, 0f),
            -11f
        );
        built.R03 = CreateRoom(
            parent,
            "R03_ChasmOverlook",
            new Vector2(26f, FloorBottom),
            new Vector2(53f, 7.4f),
            new Vector3(28.6f, PlayerSpawnY, 0f),
            -11f
        );

        BuildR01(built.R01.transform);
        BuildR02(built.R02.transform, out built.Dummy);
        BuildR03(built.R03.transform, out built.HubLedge, out built.Drawbridge, out built.Chasm);

        built.SpawnR01 = CreateSpawn(built.R01.transform, "SpawnR01", new Vector3(-20f, PlayerSpawnY, 0f));
        built.ArrivalR01FromR02 = CreateSpawn(
            built.R01.transform,
            "ArrivalR01FromR02",
            new Vector3(-4f, PlayerSpawnY, 0f)
        );
        built.SpawnR02FromR01 = CreateSpawn(
            built.R02.transform,
            "SpawnR02FromR01",
            new Vector3(2.5f, PlayerSpawnY, 0f)
        );
        built.SpawnR02FromR03 = CreateSpawn(
            built.R02.transform,
            "SpawnR02FromR03",
            new Vector3(19.8f, PlayerSpawnY, 0f)
        );
        built.SpawnR03FromR02 = CreateSpawn(
            built.R03.transform,
            "SpawnR03FromR02",
            new Vector3(28.6f, PlayerSpawnY, 0f)
        );

        CreateDoor(
            built.R01.transform,
            "DoorR01ToR02",
            new Vector3(-1.55f, -6.15f, 0f),
            new Vector2(1.5f, 2.8f),
            built.R02,
            built.SpawnR02FromR01
        );
        CreateDoor(
            built.R02.transform,
            "DoorR02ToR01",
            new Vector3(0.95f, -6.15f, 0f),
            new Vector2(1.5f, 2.8f),
            built.R01,
            built.ArrivalR01FromR02
        );
        CreateDoor(
            built.R02.transform,
            "DoorR02ToR03",
            new Vector3(22.05f, -6.15f, 0f),
            new Vector2(1.5f, 2.8f),
            built.R03,
            built.SpawnR03FromR02
        );
        CreateDoor(
            built.R03.transform,
            "DoorR03ToR02",
            new Vector3(26.95f, -6.15f, 0f),
            new Vector2(1.5f, 2.8f),
            built.R02,
            built.SpawnR02FromR03
        );

        return built;
    }

    private static void BuildR01(Transform room)
    {
        AddSolid(room, "FloorWest", FloorPiece(-19.15f, 5.7f), new Vector2(5.7f, FloorHeight), SolidColor, 1, true);
        AddSolid(room, "CatchGap", new Vector3(-13.3f, -8.325f, 0f), new Vector2(2.2f, 0.55f), CatchColor, 1, true);
        AddSolid(room, "FloorMid", FloorPiece(-10.9f, 2.6f), new Vector2(2.6f, FloorHeight), SolidColor, 1, true);
        AddSolid(room, "FloorEast", FloorPiece(-4.2f, 6.4f), new Vector2(6.4f, FloorHeight), SolidColor, 1, true);

        AddSolid(room, "Ceiling", new Vector3(-11.5f, 3.05f, 0f), new Vector2(21f, 0.7f), WallColor, 1, true);
        AddSolid(room, "WallWest", new Vector3(-21.6f, -2.6f, 0f), new Vector2(0.8f, 12f), WallColor, 1, true);
        AddSolid(room, "WallEastLower", new Vector3(-1.4f, -8.15f, 0f), new Vector2(0.8f, 1.5f), WallColor, 1, true);
        AddSolid(room, "WallEastUpper", new Vector3(-1.4f, -1.15f, 0f), new Vector2(0.8f, 8.5f), WallColor, 1, true);

        AddSolid(room, "StepLow", new Vector3(-15.6f, -6.8f, 0f), new Vector2(2.4f, 1.2f), StepColor, 2, true);
        AddSolid(room, "StepAfterGap", new Vector3(-8.6f, -6.85f, 0f), new Vector2(2.4f, 1.1f), StepColor, 2, true);
        // Ends at -4.5 so the return spawn at -4 lands clear of the step.
        AddSolid(room, "StepDoor", new Vector3(-5.45f, -6.9f, 0f), new Vector2(1.9f, 1.0f), StepColor, 2, true);
        AddSolid(room, "BankShelf", new Vector3(-20.9f, -6.9f, 0f), new Vector2(0.6f, 1.0f), StepColor, 2, true);
        AddSolid(room, "StepCrest", new Vector3(-7.2f, -6.35f, 0f), new Vector2(1.6f, 2.1f), StepColor, 2, true);

        AddBackground(room, "ShorePrismA", new Vector3(-21.15f, -6.55f, 0f), new Vector3(1.6f, 2.4f, 1f), BackgroundColor, 18f, exactColor: true);
        AddBackground(room, "ShorePrismB", new Vector3(-20.55f, -6.15f, 0f), new Vector3(1.1f, 1.8f, 1f), BackgroundColor, -22f, exactColor: true);
        AddBackground(room, "ShoreBand", new Vector3(-11.5f, -8.15f, 0f), new Vector3(20.4f, 0.7f, 1f), LakeColor, 0f, exactColor: true);

        AddDoorFrame(room, "DoorFrameEast", new Vector3(-1.55f, -6.15f, 0f), new Vector2(0.28f, 2.9f));
        TutorialPrompt.Create(room, "PromptMove", new Vector3(-19.55f, -5.55f, 0f), "A D");
        TutorialPrompt.Create(room, "PromptJump", new Vector3(-17.35f, -5.45f, 0f), "Space");
        DressR01(room);
    }

    private static void DressR01(Transform room)
    {
        GreyboxDressing.AqueductRow(room, "FarAqueduct", -20.2f, FloorTop, 4.4f, 4, 6.4f, 2);
        GreyboxDressing.Pillar(room, "MidPillar", -15.2f, FloorTop, 7.6f);
        GreyboxDressing.HangingChain(room, "HangingChainA", new Vector2(-17.6f, 2.7f), new Vector2(-16.4f, -2.6f));
        GreyboxDressing.HangingChain(room, "HangingChainB", new Vector2(-8.4f, 2.7f), new Vector2(-9.8f, -2.2f));
        GreyboxDressing.EdgeShards(room, -22f, -1f, FloorTop);

        GreyboxDressing.LightPool(room, new Vector2(-19.4f, -6.95f), new Vector2(3.6f, 0.9f));
        GreyboxDressing.FogBand(room, new Vector2(-13.3f, -7.7f), new Vector2(3.8f, 1.0f));
        GreyboxDressing.Glyph(room, "GlyphStreakTease", new Vector2(-21.6f, -0.4f), 1.5f, 2);

        Transform bell = GreyboxDressing.BeginHitProp(room, "R01_BellStone", new Vector2(-10.9f, FloorTop + 0.6f));
        GreyboxDressing.Shape(bell, "Bell", new Vector2(-10.9f, FloorTop + 0.72f), new Vector2(0.62f, 0.72f), GreyboxDressing.StoneColor, GreyboxDressing.PropOrder);
        GreyboxDressing.Shape(bell, "Crown", new Vector2(-10.9f, FloorTop + 1.16f), new Vector2(0.28f, 0.2f), GreyboxDressing.StoneColor, GreyboxDressing.PropOrder);
        GreyboxDressing.Shape(bell, "Lip", new Vector2(-10.9f, FloorTop + 0.38f), new Vector2(0.9f, 0.14f), GreyboxDressing.StoneColor, GreyboxDressing.PropOrder);
        GreyboxDressing.Shape(bell, "Plinth", new Vector2(-10.9f, FloorTop + 0.14f), new Vector2(0.7f, 0.28f), GreyboxDressing.FarColor, GreyboxDressing.PropOrder);
        GreyboxDressing.FinishHitProp(bell, new Vector2(0.9f, 1.2f), GreyboxDressing.DustColor);

        GreyboxDressing.WaterStrip(room, new Vector2(-11.5f, -8.15f), new Vector2(18.5f, 0.16f), 1f);
        GreyboxDressing.AmbientMotes(room, new Vector2(-11.5f, -5.6f), new Vector2(18f, 4.2f));
        GreyboxDressing.MoteTrail(room, new Vector2(-19.2f, -6.5f), new Vector2(-2.4f, -6.4f), 10);
        GreyboxDressing.BreakableUrn(room, "R01_UrnA", -9.85f, FloorTop);
        GreyboxDressing.BreakableUrn(room, "R01_UrnB", -7.05f, FloorTop);
        DressGroundR01(room);
        GreyboxDressing.FinishRoomLife(room, room.GetComponent<RoomArea>());
    }

    private static void DressGroundR01(Transform room)
    {
        GreyboxDressing.EdgeHighlight(room, new Vector2(-19.15f, FloorTop + 0.02f), 5.4f);
        GreyboxDressing.EdgeHighlight(room, new Vector2(-10.9f, FloorTop + 0.02f), 2.4f);
        GreyboxDressing.EdgeHighlight(room, new Vector2(-4.2f, FloorTop + 0.02f), 6.0f);
        GreyboxDressing.EdgeHighlight(room, new Vector2(-15.6f, -6.18f), 2.2f);
        GreyboxDressing.Rubble(room, "RubbleA", new Vector2(-18.2f, FloorTop + 0.12f), 0.28f, 18f);
        GreyboxDressing.Rubble(room, "RubbleB", new Vector2(-6.4f, FloorTop + 0.1f), 0.22f, -24f);
        GreyboxDressing.Crack(room, "CrackA", new Vector2(-17.4f, FloorTop + 0.03f), 0.7f, -8f);
        GreyboxDressing.Puddle(room, "PuddleA", new Vector2(-12.1f, FloorTop + 0.04f), new Vector2(0.7f, 0.12f));
    }

    private static void BuildR02(Transform room, out DummyTarget dummy)
    {
        AddSolid(room, "FloorWest", FloorPiece(4.7f, 9.4f), new Vector2(9.4f, FloorHeight), SolidColor, 1, true);
        AddSolid(room, "CatchGap", new Vector3(12.95f, -8.325f, 0f), new Vector2(2.7f, 0.55f), CatchColor, 1, true);
        AddSolid(room, "FloorEast", FloorPiece(18.65f, 8.7f), new Vector2(8.7f, FloorHeight), SolidColor, 1, true);

        AddSolid(room, "Ceiling", new Vector3(11.5f, 5.05f, 0f), new Vector2(23f, 0.7f), WallColor, 1, true);
        AddSolid(room, "WallWestLower", new Vector3(0.4f, -8.15f, 0f), new Vector2(0.8f, 1.5f), WallColor, 1, true);
        AddSolid(room, "WallWestUpper", new Vector3(0.4f, -0.15f, 0f), new Vector2(0.8f, 10.5f), WallColor, 1, true);
        AddSolid(room, "WallEastLower", new Vector3(22.6f, -8.15f, 0f), new Vector2(0.8f, 1.5f), WallColor, 1, true);
        AddSolid(room, "WallEastUpper", new Vector3(22.6f, -0.15f, 0f), new Vector2(0.8f, 10.5f), WallColor, 1, true);

        dummy = CreateDummy(room, new Vector3(7f, PlayerSpawnY, 0f));
        // Raised so the key stays readable above a player standing on the strut.
        TutorialPrompt.Create(room, "PromptAttack", new Vector3(5.15f, -4.7f, 0f), "J");
        AddSolid(room, "HopStrut", new Vector3(4.675f, -6.9f, 0f), new Vector2(1.45f, 1.0f), StepColor, 2, true);

        AddSolid(room, "StepUp", new Vector3(10.4f, -6.65f, 0f), new Vector2(2.4f, 1.5f), StepColor, 2, true);
        AddSolid(room, "DropLip", new Vector3(15.5f, -6.8f, 0f), new Vector2(2.4f, 1.2f), StepColor, 2, true);

        AddSolid(room, "TideStep", new Vector3(18.5f, -6.9f, 0f), new Vector2(1.2f, 1.0f), StepColor, 2, true);

        AddBackground(room, "DirgeRecess", new Vector3(18.9f, -1.55f, 0f), new Vector3(4.4f, 4.2f, 1f), DirgeRecessColor, 0f, -1);
        CreateDirgePillar(room, "DirgePillarA", new Vector3(17.6f, -1.35f, 0f), 3.2f);
        CreateDirgePillar(room, "DirgePillarB", new Vector3(18.9f, -1.5f, 0f), 2.9f);
        CreateDirgePillar(room, "DirgePillarC", new Vector3(20.15f, -1.25f, 0f), 3.4f);

        AddDoorFrame(room, "DoorFrameWest", new Vector3(0.95f, -6.15f, 0f), new Vector2(0.28f, 2.9f));
        AddDoorFrame(room, "DoorFrameEast", new Vector3(22.05f, -6.15f, 0f), new Vector2(0.28f, 2.9f));
        DressR02(room);
    }

    private static void DressR02(Transform room)
    {
        GreyboxDressing.AqueductRow(room, "FarAqueduct", 1.8f, FloorTop, 4.8f, 4, 7.2f, 1);
        GreyboxDressing.Pillar(room, "MidPillar", 9.6f, FloorTop, 8.2f);
        GreyboxDressing.HangingChain(room, "HangingChainA", new Vector2(4.2f, 4.7f), new Vector2(5.6f, -1.8f));
        GreyboxDressing.HangingChain(room, "HangingChainB", new Vector2(15.8f, 4.7f), new Vector2(14.6f, -1.4f));
        GreyboxDressing.EdgeShards(room, 0f, 23f, FloorTop);

        GreyboxDressing.LightPool(room, new Vector2(7.2f, -6.95f), new Vector2(3.6f, 0.9f));
        GreyboxDressing.Shape(room, "LightShaft", new Vector2(12.6f, -2f), new Vector2(1.7f, 14f), GreyboxDressing.LightShaftColor, GreyboxDressing.ShaftOrder, -9f);
        GreyboxDressing.FogBand(room, new Vector2(12.95f, -7.7f), new Vector2(4.2f, 1.0f));

        GreyboxDressing.Amphora(room, "AmphoraA", 20.55f, FloorTop, 0.95f);
        GreyboxDressing.Amphora(room, "AmphoraB", 21.1f, FloorTop, 0.7f);
        GreyboxDressing.Glyph(room, "GlyphTideTease", new Vector2(0.4f, 1.6f), 1.1f, 2);

        // On top of DropLip, so the attack lines up right after the gap jump.
        const float lipTop = -6.2f;
        Transform ring = GreyboxDressing.BeginHitProp(room, "R02_MooringRing", new Vector2(15.6f, lipTop + 0.6f));
        GreyboxDressing.Shape(ring, "RingTop", new Vector2(15.6f, lipTop + 0.98f), new Vector2(0.7f, 0.14f), GreyboxDressing.StoneColor, GreyboxDressing.PropOrder);
        GreyboxDressing.Shape(ring, "RingBottom", new Vector2(15.6f, lipTop + 0.42f), new Vector2(0.7f, 0.14f), GreyboxDressing.StoneColor, GreyboxDressing.PropOrder);
        GreyboxDressing.Shape(ring, "RingWest", new Vector2(15.32f, lipTop + 0.7f), new Vector2(0.14f, 0.7f), GreyboxDressing.StoneColor, GreyboxDressing.PropOrder);
        GreyboxDressing.Shape(ring, "RingEast", new Vector2(15.88f, lipTop + 0.7f), new Vector2(0.14f, 0.7f), GreyboxDressing.StoneColor, GreyboxDressing.PropOrder);
        GreyboxDressing.Shape(ring, "Post", new Vector2(15.6f, lipTop + 0.18f), new Vector2(0.3f, 0.36f), GreyboxDressing.FarColor, GreyboxDressing.PropOrder);
        GreyboxDressing.FinishHitProp(ring, new Vector2(0.8f, 1.2f), GreyboxDressing.DustColor);

        GreyboxDressing.WaterStrip(room, new Vector2(11.5f, -8.15f), new Vector2(20f, 0.18f), 1.7f);
        GreyboxDressing.AmbientMotes(room, new Vector2(11.5f, -5.4f), new Vector2(20f, 4.4f));
        GreyboxDressing.MoteTrail(room, new Vector2(8.2f, -6.3f), new Vector2(21.2f, -6.4f), 10);
        GreyboxDressing.BreakableUrn(room, "R02_UrnA", 3.2f, FloorTop);
        GreyboxDressing.BreakableUrn(room, "R02_UrnB", 9.3f, FloorTop);
        GreyboxDressing.BreakableUrn(room, "R02_UrnC", 17.3f, FloorTop);
        DressGroundR02(room);
        GreyboxDressing.FinishRoomLife(room, room.GetComponent<RoomArea>());
    }

    private static void DressGroundR02(Transform room)
    {
        GreyboxDressing.EdgeHighlight(room, new Vector2(4.7f, FloorTop + 0.02f), 8.8f);
        GreyboxDressing.EdgeHighlight(room, new Vector2(18.65f, FloorTop + 0.02f), 8.2f);
        GreyboxDressing.EdgeHighlight(room, new Vector2(4.675f, -6.38f), 1.3f);
        GreyboxDressing.Rubble(room, "RubbleA", new Vector2(2.2f, FloorTop + 0.1f), 0.24f, 12f);
        GreyboxDressing.Crack(room, "CrackA", new Vector2(8.4f, FloorTop + 0.03f), 0.8f, 6f);
        GreyboxDressing.Puddle(room, "PuddleA", new Vector2(6.2f, FloorTop + 0.04f), new Vector2(1.1f, 0.14f));
        GreyboxDressing.Puddle(room, "PuddleB", new Vector2(16.8f, FloorTop + 0.04f), new Vector2(0.9f, 0.12f));
        GreyboxDressing.Puddle(room, "PuddleC", new Vector2(19.4f, FloorTop + 0.04f), new Vector2(0.7f, 0.11f));
    }

    private static void BuildR03(Transform room, out Transform hubLedge, out Transform drawbridge, out Transform chasm)
    {
        AddSolid(room, "FloorWest", FloorPiece(33.75f, 15.5f), new Vector2(15.5f, FloorHeight), SolidColor, 1, true);
        AddSolid(room, "FloorEast", FloorPiece(49f, 8f), new Vector2(8f, FloorHeight), SolidColor, 1, true);
        AddSolid(room, "Ceiling", new Vector3(39.5f, 7.05f, 0f), new Vector2(27f, 0.7f), WallColor, 1, true);
        AddSolid(room, "WallWestLower", new Vector3(26.4f, -8.15f, 0f), new Vector2(0.8f, 1.5f), WallColor, 1, true);
        AddSolid(room, "WallWestUpper", new Vector3(26.4f, 0.85f, 0f), new Vector2(0.8f, 12.5f), WallColor, 1, true);
        AddSolid(room, "CliffEast", new Vector3(52.6f, -0.6f, 0f), new Vector2(0.8f, 16f), WallColor, 1, true);

        AddBackground(room, "LakeBand", new Vector3(39.5f, -8.05f, 0f), new Vector3(26.2f, 1.1f, 1f), LakeColor, 0f, exactColor: true);
        AddBackground(room, "LakeDeep", new Vector3(43.25f, -10.1f, 0f), new Vector3(4.2f, 3.4f, 1f), LakeColor, 0f, exactColor: true);
        AddBackground(room, "ShoreWest", new Vector3(40.7f, -7.85f, 0f), new Vector3(1.6f, 0.45f, 1f), BackgroundColor, 12f, exactColor: true);
        AddBackground(room, "ShoreEast", new Vector3(47.55f, -7.85f, 0f), new Vector3(1.8f, 0.5f, 1f), BackgroundColor, -12f, exactColor: true);
        AddBackground(room, "EastBankMarker", new Vector3(47.55f, -6.55f, 0f), new Vector3(0.22f, 1.15f, 1f), MarkerColor, 0f);
        chasm = CreateChasmPit(room, new Vector3(43.25f, -9.35f, 0f));

        AddAqueductSegment(room, "AqueductWest", new Vector3(32.4f, -0.85f, 0f), 7.2f);
        AddAqueductSegment(room, "AqueductMid", new Vector3(39.6f, -1.0f, 0f), 5.4f);
        AddAqueductSegment(room, "AqueductEast", new Vector3(46.8f, -0.8f, 0f), 6.6f);

        // Steps here must stay at 1.1u or lower: anything taller lets a single
        // jump catch the 4.5u hub ledge.
        AddSolid(room, "OverlookStep", new Vector3(30.5f, -6.85f, 0f), new Vector2(1.4f, 1.1f), StepColor, 2, true);
        AddSolid(room, "HubStep", new Vector3(33.1f, -6.9f, 0f), new Vector2(1.2f, 1.0f), StepColor, 2, true);
        AddSolid(room, "AlcoveStep", new Vector3(35.6f, -6.85f, 0f), new Vector2(1.2f, 1.1f), StepColor, 2, true);
        AddSolid(room, "ChasmStep", new Vector3(39.5f, -6.9f, 0f), new Vector2(1.2f, 1.0f), StepColor, 2, true);
        AddSolid(room, "EastBankStep", new Vector3(46.75f, -6.9f, 0f), new Vector2(1.1f, 1.0f), StepColor, 2, true);

        float ledgeTop = FloorTop + HubLedgeRise;
        hubLedge = AddSolid(
            room,
            "BeatificLedge",
            new Vector3(35.6f, ledgeTop - 0.22f, 0f),
            new Vector2(4.6f, 0.44f),
            LedgeColor,
            2,
            true
        ).transform;
        AddBackground(room, "LedgeMarker", new Vector3(35.6f, ledgeTop + 0.55f, 0f), new Vector3(0.28f, 1.1f, 1f), MarkerColor, 0f);

        drawbridge = CreateDrawbridge(room, new Vector3(50.15f, FloorTop, 0f));
        AddDoorFrame(room, "DoorFrameWest", new Vector3(26.95f, -6.15f, 0f), new Vector2(0.28f, 2.9f));
        DressR03(room);
    }

    private static void DressR03(Transform room)
    {
        // Far bank wall in stepped blocks, left open over the chasm.
        Transform bank = GreyboxDressing.Group(room, "FarBankWall");
        AddBankBlock(bank, "BlockA", 26.8f, 31.4f, 4.6f);
        AddBankBlock(bank, "BlockB", 31.4f, 38.6f, 6.6f);
        AddBankBlock(bank, "BlockC", 38.6f, 41.8f, 5.0f);
        AddBankBlock(bank, "BlockD", 45.2f, 48.4f, 5.8f);
        AddBankBlock(bank, "BlockE", 48.4f, 52.2f, 8.2f);

        GreyboxDressing.ChainTensioner(room, "TensionerWest", 40.4f, FloorTop, 5.6f);
        GreyboxDressing.ChainTensioner(room, "TensionerEast", 46.0f, FloorTop, 6.4f);
        GreyboxDressing.HangingChain(room, "HangingChainA", new Vector2(40.4f, -1.8f), new Vector2(46.0f, -1.0f));
        GreyboxDressing.HangingChain(room, "HangingChainB", new Vector2(30.6f, 6.7f), new Vector2(29.4f, -1.6f));
        GreyboxDressing.EdgeShards(room, 26f, 53f, FloorTop);

        GreyboxDressing.LightPool(room, new Vector2(49.0f, -6.95f), new Vector2(3.2f, 0.9f));
        GreyboxDressing.FogBand(room, new Vector2(43.25f, -7.8f), new Vector2(5.2f, 1.2f));

        BuildAlcove(room);

        Transform lockChain = GreyboxDressing.BeginHitProp(room, "R03_LockChain", new Vector2(49.2f, FloorTop + 1.0f));
        GreyboxDressing.Shape(lockChain, "LockPlate", new Vector2(49.2f, FloorTop + 0.85f), new Vector2(0.5f, 0.6f), GreyboxDressing.RustColor, GreyboxDressing.PropOrder);
        for (int i = 0; i < 8; i++)
        {
            float width = i % 2 == 0 ? 0.2f : 0.1f;
            GreyboxDressing.Shape(lockChain, "Link" + i, new Vector2(49.2f, FloorTop + 1.3f + 0.34f * i), new Vector2(width, 0.36f), GreyboxDressing.RustColor, GreyboxDressing.PropOrder);
        }

        GreyboxDressing.FinishHitProp(lockChain, new Vector2(0.6f, 1.6f), GreyboxDressing.DustColor);

        GreyboxDressing.WaterStrip(room, new Vector2(43.25f, -8.05f), new Vector2(8.5f, 0.16f), 1.2f);
        GreyboxDressing.AmbientMotes(room, new Vector2(39.5f, -5.4f), new Vector2(24f, 4.6f));
        GreyboxDressing.MoteTrail(room, new Vector2(32.4f, -6.2f), new Vector2(48.6f, -6.4f), 11);
        GreyboxDressing.BreakableUrn(room, "R03_UrnA", 31.8f, FloorTop);
        GreyboxDressing.BreakableUrn(room, "R03_UrnB", 38.1f, FloorTop);
        GreyboxDressing.BreakableUrn(room, "R03_UrnC", 45.6f, FloorTop);
        BuildShade(room);
        DressGroundR03(room);
        GreyboxDressing.FinishRoomLife(room, room.GetComponent<RoomArea>());
    }

    private static void DressGroundR03(Transform room)
    {
        GreyboxDressing.EdgeHighlight(room, new Vector2(33.75f, FloorTop + 0.02f), 14.8f);
        GreyboxDressing.EdgeHighlight(room, new Vector2(49f, FloorTop + 0.02f), 7.4f);
        GreyboxDressing.Rubble(room, "RubbleA", new Vector2(29.2f, FloorTop + 0.1f), 0.26f, -16f);
        GreyboxDressing.Rubble(room, "RubbleB", new Vector2(47.8f, FloorTop + 0.1f), 0.22f, 20f);
        GreyboxDressing.Crack(room, "CrackA", new Vector2(37.2f, FloorTop + 0.03f), 0.75f, 10f);
        GreyboxDressing.Puddle(room, "PuddleA", new Vector2(40.2f, FloorTop + 0.04f), new Vector2(0.8f, 0.12f));
    }

    private static void BuildShade(Transform room)
    {
        Transform shade = GreyboxDressing.Group(room, "R03_Shade");
        shade.position = new Vector3(48.25f, FloorTop, 0f);
        Color ink = new Color(0.05f, 0.05f, 0.06f, 0.82f);
        GreyboxDressing.Shape(shade, "Body", new Vector2(48.25f, FloorTop + 0.85f), new Vector2(0.42f, 1.15f), ink, 3);
        GreyboxDressing.Shape(shade, "Head", new Vector2(48.25f, FloorTop + 1.55f), new Vector2(0.32f, 0.32f), ink, 3);
        GreyboxDressing.Shape(shade, "Cloak", new Vector2(48.25f, FloorTop + 0.55f), new Vector2(0.62f, 0.7f), ink, 2);

        GameObject labelObject = new GameObject("ShadeLine");
        labelObject.transform.SetParent(shade, false);
        labelObject.transform.position = new Vector3(48.25f, FloorTop + 2.15f, 0f);
        TextMesh label = labelObject.AddComponent<TextMesh>();
        label.text = GreyboxShade.PlaceholderLine;
        label.fontSize = 28;
        label.characterSize = 0.045f;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.color = GreyboxDressing.GlyphColor;
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        MeshRenderer renderer = labelObject.GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            renderer.sortingOrder = 8;
            if (label.font != null)
            {
                renderer.sharedMaterial = label.font.material;
            }
        }

        shade.gameObject.AddComponent<GreyboxShade>().Configure(label);
    }

    /// <summary>
    /// Recess under the hub ledge. The frame is drawn only, so the player can
    /// always walk or jump in and out; AlcoveStep is its one solid piece.
    /// </summary>
    private static void BuildAlcove(Transform room)
    {
        Transform alcove = GreyboxDressing.Group(room, "R03_SecretAlcove");
        const float ledgeBottom = FloorTop + HubLedgeRise - 0.44f;
        float height = ledgeBottom - FloorTop;
        GreyboxDressing.Shape(alcove, "Recess", new Vector2(35.6f, FloorTop + height * 0.5f), new Vector2(4.2f, height), GreyboxDressing.MidColor, -1);
        GreyboxDressing.Shape(alcove, "LintelWest", new Vector2(33.6f, ledgeBottom - 0.6f), new Vector2(0.4f, 1.2f), GreyboxDressing.FarColor, 0);
        GreyboxDressing.Shape(alcove, "LintelEast", new Vector2(37.6f, ledgeBottom - 0.6f), new Vector2(0.4f, 1.2f), GreyboxDressing.FarColor, 0);
        GreyboxDressing.Shape(alcove, "EntranceGlint", new Vector2(33.6f, ledgeBottom - 1.05f), new Vector2(0.12f, 0.34f), GreyboxDressing.GlyphColor, 1, -10f);
        GreyboxDressing.Glyph(alcove, "AlcoveGlyph", new Vector2(35.6f, -4.7f), 0.8f, 1);

        // Placeholder wording until narrative supplies the real line.
        TutorialPrompt lore = TutorialPrompt.Create(alcove, "LoreMarker", new Vector3(35.6f, -3.95f, 0f), "We sang until the water answered");
        lore.GetComponent<TextMesh>().characterSize = 0.045f;
        lore.GetComponent<MeshRenderer>().sortingOrder = 1;
    }

    private static void AddBankBlock(Transform parent, string name, float left, float right, float height)
    {
        GreyboxDressing.Shape(
            parent,
            name,
            new Vector2((left + right) * 0.5f, FloorTop + height * 0.5f),
            new Vector2(right - left, height),
            GreyboxDressing.FarColor,
            GreyboxDressing.FarOrder
        );
    }

    private static Vector3 FloorPiece(float centerX, float width)
    {
        return new Vector3(centerX, FloorCenterY, 0f);
    }

    private static RoomArea CreateRoom(
        Transform parent,
        string id,
        Vector2 min,
        Vector2 max,
        Vector3 spawn,
        float killPlane)
    {
        GameObject roomObject = new GameObject(id);
        roomObject.transform.SetParent(parent, false);
        RoomArea area = roomObject.AddComponent<RoomArea>();
        area.Configure(id, min, max, spawn, killPlane);
        return area;
    }

    private static Transform CreateSpawn(Transform parent, string name, Vector3 position)
    {
        GameObject spawn = new GameObject(name);
        spawn.transform.SetParent(parent, false);
        spawn.transform.position = position;
        return spawn.transform;
    }

    private static RoomDoor CreateDoor(
        Transform parent,
        string name,
        Vector3 position,
        Vector2 size,
        RoomArea destination,
        Transform spawn)
    {
        GameObject doorObject = new GameObject(name);
        doorObject.transform.SetParent(parent, false);
        doorObject.transform.position = position;

        BoxCollider2D box = doorObject.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = size;

        RoomDoor door = doorObject.AddComponent<RoomDoor>();
        door.Configure(destination, spawn, false);
        return door;
    }

    private static DummyTarget CreateDummy(Transform parent, Vector3 position)
    {
        Vector2 size = new Vector2(0.95f, 1.45f);
        Transform dummy = GreyboxDressing.BeginHitProp(parent, "R02_Dummy", position);

        // The body hangs from a pivot at its base so a topple never moves the trigger.
        Transform pivot = GreyboxDressing.Group(dummy, "TopplePivot");
        pivot.localPosition = new Vector3(0f, -size.y * 0.5f, 0f);
        GreyboxDressing.Shape(pivot, "Body", position, size, DummyColor, GreyboxDressing.PropOrder, 0f, false);
        return GreyboxDressing.FinishHitProp(dummy, size, GreyboxDressing.StrawColor, pivot);
    }

    private static void CreateDirgePillar(Transform parent, string name, Vector3 position, float height)
    {
        AddBackground(parent, name, position, new Vector3(0.55f, height, 1f), DirgeColor, 0f, 1);
        AddBackground(
            parent,
            name + "Band",
            position + new Vector3(0f, 0.25f, 0f),
            new Vector3(0.78f, 0.18f, 1f),
            DirgeBand,
            0f,
            1
        );
    }

    private static Transform CreateChasmPit(Transform parent, Vector3 position)
    {
        GameObject pit = new GameObject("R03_ChasmPit");
        pit.transform.SetParent(parent, false);
        pit.transform.position = position;

        BoxCollider2D box = pit.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(3.0f, 2.4f);
        pit.AddComponent<HazardVolume>();
        pit.AddComponent<PitHazard>();

        Transform defaultVisual = pit.transform.Find("GreyboxPit");
        if (defaultVisual != null)
        {
            Object.Destroy(defaultVisual.gameObject);
        }

        const float gapWidth = 3.5f;
        AddBackground(parent, "ChasmFill", new Vector3(position.x, FloorTop - 1.5f, 0f), new Vector3(gapWidth, 3.0f, 1f), LakeColor, 0f, exactColor: true);
        AddBackground(parent, "ChasmRimWest", new Vector3(position.x - gapWidth * 0.5f, FloorTop - 0.04f, 0f), new Vector3(0.16f, 0.18f, 1f), SolidColor, 0f);
        AddBackground(parent, "ChasmRimEast", new Vector3(position.x + gapWidth * 0.5f, FloorTop - 0.04f, 0f), new Vector3(0.16f, 0.18f, 1f), SolidColor, 0f);
        return pit.transform;
    }

    private static Transform CreateDrawbridge(Transform parent, Vector3 hinge)
    {
        GameObject bridge = new GameObject("R03_DrawbridgeRaised");
        bridge.transform.SetParent(parent, false);
        bridge.transform.position = hinge;
        bridge.transform.rotation = Quaternion.Euler(0f, 0f, 8f);

        GameObject leaf = AddSolid(
            bridge.transform,
            "Leaf",
            hinge + new Vector3(0f, 2.55f, 0f),
            new Vector2(0.55f, 5.1f),
            BridgeColor,
            3,
            true
        );
        leaf.transform.localPosition = new Vector3(0f, 2.55f, 0f);
        leaf.transform.localRotation = Quaternion.identity;

        GameObject postA = AddSolid(parent, "AnchorPostA", new Vector3(51.55f, -3.55f, 0f), new Vector2(0.32f, 4.5f), BridgeColor, 2, true);
        GameObject postB = AddSolid(parent, "AnchorPostB", new Vector3(52.05f, -3.7f, 0f), new Vector2(0.26f, 4.2f), BridgeColor, 2, true);
        GreyboxDressing.UseExactColor(leaf.GetComponent<SpriteRenderer>());
        GreyboxDressing.UseExactColor(postA.GetComponent<SpriteRenderer>());
        GreyboxDressing.UseExactColor(postB.GetComponent<SpriteRenderer>());

        Vector3 leafTop = hinge + (Quaternion.Euler(0f, 0f, 8f) * new Vector3(0f, 5.1f, 0f));
        AddChain(parent, "ChainA", leafTop, new Vector3(51.55f, -0.75f, 0f));
        AddChain(parent, "ChainB", leafTop + new Vector3(0.08f, -0.15f, 0f), new Vector3(51.95f, -0.75f, 0f));
        return bridge.transform;
    }

    private static void AddChain(Transform parent, string name, Vector3 from, Vector3 to)
    {
        Vector3 delta = to - from;
        float length = delta.magnitude;
        GameObject chain = new GameObject(name);
        chain.transform.SetParent(parent, false);
        chain.transform.position = (from + to) * 0.5f;
        chain.transform.rotation = Quaternion.FromToRotation(Vector3.up, delta.normalized);
        chain.transform.localScale = new Vector3(0.08f, length, 1f);

        SpriteRenderer renderer = chain.AddComponent<SpriteRenderer>();
        renderer.sprite = HazardGreybox.WhiteSprite();
        renderer.color = ChainColor;
        renderer.sortingOrder = 3;
        GreyboxDressing.UseExactColor(renderer);
    }

    private static void AddAqueductSegment(Transform parent, string name, Vector3 position, float width)
    {
        // Between the far wall and the mid silhouettes.
        const int order = GreyboxDressing.FarOrder + 1;
        AddBackground(parent, name + "Top", position, new Vector3(width, 0.16f, 1f), AqueductColor, 0f, order, true);
        AddBackground(
            parent,
            name + "Hollow",
            position + new Vector3(0f, -0.28f, 0f),
            new Vector3(width * 0.86f, 0.28f, 1f),
            AqueductHollow,
            0f,
            order,
            true
        );
        AddBackground(
            parent,
            name + "Bottom",
            position + new Vector3(0f, -0.5f, 0f),
            new Vector3(width, 0.12f, 1f),
            AqueductColor,
            0f,
            order,
            true
        );
    }

    private static void AddDoorFrame(Transform parent, string name, Vector3 position, Vector2 size)
    {
        AddBackground(parent, name, position, new Vector3(size.x, size.y, 1f), DoorColor, 0f);
    }

    private static void AddBackground(
        Transform parent,
        string name,
        Vector3 position,
        Vector3 scale,
        Color color,
        float zRotation,
        int sortingOrder = 0,
        bool exactColor = false)
    {
        GameObject quad = new GameObject(name);
        quad.transform.SetParent(parent, false);
        quad.transform.position = position;
        quad.transform.localScale = scale;
        quad.transform.rotation = Quaternion.Euler(0f, 0f, zRotation);

        SpriteRenderer renderer = quad.AddComponent<SpriteRenderer>();
        renderer.sprite = HazardGreybox.WhiteSprite();
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;
        if (exactColor)
        {
            GreyboxDressing.UseExactColor(renderer);
        }
    }

    private static GameObject AddSolid(
        Transform parent,
        string name,
        Vector3 position,
        Vector2 size,
        Color color,
        int sortingOrder,
        bool ground)
    {
        GameObject solid = new GameObject(name);
        solid.transform.SetParent(parent, false);
        solid.transform.position = position;
        solid.transform.localScale = new Vector3(size.x, size.y, 1f);
        if (ground)
        {
            solid.layer = LayerMask.NameToLayer("Ground");
        }

        SpriteRenderer renderer = solid.AddComponent<SpriteRenderer>();
        renderer.sprite = HazardGreybox.WhiteSprite();
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;

        BoxCollider2D box = solid.AddComponent<BoxCollider2D>();
        box.size = Vector2.one;
        return solid;
    }
}
