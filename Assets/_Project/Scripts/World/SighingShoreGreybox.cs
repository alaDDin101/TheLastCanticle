using UnityEngine;

/// <summary>
/// Greybox R01-R03 for The Sighing Shore. Later rooms can extend this
/// same scene builder. Layout teaches move, jump, then attack.
/// </summary>
public static class SighingShoreGreybox
{
    public const float FloorCenterY = -8f;
    public const float FloorHeight = 1.2f;
    public const float FloorTop = -7.4f;
    public const float FloorBottom = -8.6f;
    public const float PlayerSpawnY = -6.62f;
    public const float JumpApex = 2.85f;

    public static readonly Color BankFloor = new Color(0.62f, 0.5f, 0.38f, 1f);
    public static readonly Color PassageFloor = new Color(0.38f, 0.5f, 0.56f, 1f);
    public static readonly Color HubFloor = new Color(0.42f, 0.46f, 0.4f, 1f);
    public static readonly Color WallColor = new Color(0.2f, 0.17f, 0.18f, 1f);
    public static readonly Color DoorColor = new Color(1f, 0.5f, 0.1f, 1f);
    public static readonly Color StepColor = new Color(0.7f, 0.62f, 0.48f, 1f);
    public static readonly Color CatchColor = new Color(0.48f, 0.4f, 0.32f, 1f);
    public static readonly Color DummyColor = new Color(0.75f, 0.28f, 0.32f, 1f);
    public static readonly Color DirgeColor = new Color(0.86f, 0.82f, 0.7f, 1f);
    public static readonly Color DirgeBand = new Color(0.55f, 0.42f, 0.62f, 1f);
    public static readonly Color AqueductColor = new Color(0.5f, 0.52f, 0.56f, 1f);
    public static readonly Color LakeColor = new Color(0.08f, 0.16f, 0.24f, 1f);
    public static readonly Color LedgeColor = new Color(0.78f, 0.7f, 0.42f, 1f);
    public static readonly Color BridgeColor = new Color(0.46f, 0.32f, 0.22f, 1f);
    public static readonly Color LockColor = new Color(0.72f, 0.18f, 0.16f, 1f);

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
            new Vector2(-34.5f, FloorBottom),
            new Vector2(-3.5f, 8.4f),
            new Vector3(-30f, PlayerSpawnY, 0f),
            -11f
        );
        built.R02 = CreateRoom(
            parent,
            "R02_TidalPassage",
            new Vector2(0f, FloorBottom),
            new Vector2(31f, 8.4f),
            new Vector3(2.6f, PlayerSpawnY, 0f),
            -11f
        );
        built.R03 = CreateRoom(
            parent,
            "R03_ChasmOverlook",
            new Vector2(34.5f, FloorBottom),
            new Vector2(70.5f, 10.8f),
            new Vector3(37.2f, PlayerSpawnY, 0f),
            -11f
        );

        BuildR01(built.R01.transform);
        BuildR02(built.R02.transform, out built.Dummy);
        BuildR03(built.R03.transform, out built.HubLedge, out built.Drawbridge, out built.Chasm);

        built.SpawnR01 = CreateSpawn(built.R01.transform, "SpawnR01", new Vector3(-30f, PlayerSpawnY, 0f));
        built.ArrivalR01FromR02 = CreateSpawn(
            built.R01.transform,
            "ArrivalR01FromR02",
            new Vector3(-6.6f, PlayerSpawnY, 0f)
        );
        built.SpawnR02FromR01 = CreateSpawn(
            built.R02.transform,
            "SpawnR02FromR01",
            new Vector3(2.6f, PlayerSpawnY, 0f)
        );
        built.SpawnR02FromR03 = CreateSpawn(
            built.R02.transform,
            "SpawnR02FromR03",
            new Vector3(28.4f, PlayerSpawnY, 0f)
        );
        built.SpawnR03FromR02 = CreateSpawn(
            built.R03.transform,
            "SpawnR03FromR02",
            new Vector3(37.2f, PlayerSpawnY, 0f)
        );

        CreateDoor(
            built.R01.transform,
            "DoorR01ToR02",
            new Vector3(-4.05f, -6.15f, 0f),
            new Vector2(1.5f, 2.8f),
            built.R02,
            built.SpawnR02FromR01
        );
        CreateDoor(
            built.R02.transform,
            "DoorR02ToR01",
            new Vector3(0.55f, -6.15f, 0f),
            new Vector2(1.5f, 2.8f),
            built.R01,
            built.ArrivalR01FromR02
        );
        CreateDoor(
            built.R02.transform,
            "DoorR02ToR03",
            new Vector3(30.45f, -6.15f, 0f),
            new Vector2(1.5f, 2.8f),
            built.R03,
            built.SpawnR03FromR02
        );
        CreateDoor(
            built.R03.transform,
            "DoorR03ToR02",
            new Vector3(35.05f, -6.15f, 0f),
            new Vector2(1.5f, 2.8f),
            built.R02,
            built.SpawnR02FromR03
        );

        return built;
    }

    private static void BuildR01(Transform room)
    {
        AddSolid(room, "FloorWest", new Vector3(-26.05f, FloorCenterY, 0f), new Vector2(16.9f, FloorHeight), BankFloor, 1, true);
        AddSolid(room, "CatchGap1", new Vector3(-16.9f, -8.3f, 0f), new Vector2(1.4f, 0.6f), CatchColor, 1, true);
        AddSolid(room, "FloorMid", new Vector3(-14.3f, FloorCenterY, 0f), new Vector2(3.8f, FloorHeight), BankFloor, 1, true);
        AddSolid(room, "CatchGap2", new Vector3(-11.55f, -8.3f, 0f), new Vector2(1.7f, 0.6f), CatchColor, 1, true);
        AddSolid(room, "FloorEast", new Vector3(-7.1f, FloorCenterY, 0f), new Vector2(7.2f, FloorHeight), BankFloor, 1, true);

        AddSolid(room, "Ceiling", new Vector3(-19f, 8f, 0f), new Vector2(31f, 0.8f), WallColor, 1, true);
        AddSolid(room, "WallWest", new Vector3(-34.2f, -0.1f, 0f), new Vector2(0.8f, 17.2f), WallColor, 1, true);
        AddSolid(room, "WallEastLower", new Vector3(-3.8f, -8.15f, 0f), new Vector2(0.8f, 1.5f), WallColor, 1, true);
        AddSolid(room, "WallEastUpper", new Vector3(-3.8f, 1.85f, 0f), new Vector2(0.8f, 12.3f), WallColor, 1, true);

        AddSolid(room, "StepLow", new Vector3(-21.2f, -7.05f, 0f), new Vector2(3.2f, 0.7f), StepColor, 2, true);
        AddSolid(room, "StepAfterGap", new Vector3(-14.3f, -6.95f, 0f), new Vector2(2.4f, 0.9f), StepColor, 2, true);

        AddDoorFrame(room, "DoorFrameEast", new Vector3(-4.05f, -6.15f, 0f), new Vector2(0.28f, 2.9f));
        TutorialPrompt.Create(room, "PromptMove", new Vector3(-27.4f, -5.55f, 0f), "A D");
        TutorialPrompt.Create(room, "PromptJump", new Vector3(-18.6f, -5.35f, 0f), "Space");
    }

    private static void BuildR02(Transform room, out DummyTarget dummy)
    {
        AddSolid(room, "Floor", new Vector3(15.5f, FloorCenterY, 0f), new Vector2(31f, FloorHeight), PassageFloor, 1, true);
        AddSolid(room, "Ceiling", new Vector3(15.5f, 8f, 0f), new Vector2(31f, 0.8f), WallColor, 1, true);
        AddSolid(room, "WallWestLower", new Vector3(0.3f, -8.15f, 0f), new Vector2(0.8f, 1.5f), WallColor, 1, true);
        AddSolid(room, "WallWestUpper", new Vector3(0.3f, 1.85f, 0f), new Vector2(0.8f, 12.3f), WallColor, 1, true);
        AddSolid(room, "WallEastLower", new Vector3(30.7f, -8.15f, 0f), new Vector2(0.8f, 1.5f), WallColor, 1, true);
        AddSolid(room, "WallEastUpper", new Vector3(30.7f, 1.85f, 0f), new Vector2(0.8f, 12.3f), WallColor, 1, true);

        dummy = CreateDummy(room, new Vector3(12.4f, PlayerSpawnY, 0f));
        TutorialPrompt.Create(room, "PromptAttack", new Vector3(12.4f, -5.15f, 0f), "J");

        // Hang low enough to read from the floor camera, high enough that a
        // full jump cannot reach the pillar bottoms (future Dirge gate tease).
        CreateDirgePillar(room, "DirgePillarA", new Vector3(19.2f, -1.05f, 0f), 3.7f);
        CreateDirgePillar(room, "DirgePillarB", new Vector3(21.1f, -1.2f, 0f), 3.4f);
        CreateDirgePillar(room, "DirgePillarC", new Vector3(22.8f, -0.95f, 0f), 3.9f);

        AddDoorFrame(room, "DoorFrameWest", new Vector3(0.55f, -6.15f, 0f), new Vector2(0.28f, 2.9f));
        AddDoorFrame(room, "DoorFrameEast", new Vector3(30.45f, -6.15f, 0f), new Vector2(0.28f, 2.9f));
    }

    private static void BuildR03(Transform room, out Transform hubLedge, out Transform drawbridge, out Transform chasm)
    {
        AddSolid(room, "FloorWest", new Vector3(46.25f, FloorCenterY, 0f), new Vector2(23.5f, FloorHeight), HubFloor, 1, true);
        AddSolid(room, "FloorEast", new Vector3(66.25f, FloorCenterY, 0f), new Vector2(8.5f, FloorHeight), HubFloor, 1, true);
        AddSolid(room, "Ceiling", new Vector3(52.5f, 10.4f, 0f), new Vector2(36f, 0.8f), WallColor, 1, true);
        AddSolid(room, "WallWestLower", new Vector3(34.8f, -8.15f, 0f), new Vector2(0.8f, 1.5f), WallColor, 1, true);
        AddSolid(room, "WallWestUpper", new Vector3(34.8f, 2.05f, 0f), new Vector2(0.8f, 16.7f), WallColor, 1, true);
        AddSolid(room, "WallEast", new Vector3(70.2f, 1.1f, 0f), new Vector2(0.8f, 19.4f), WallColor, 1, true);

        HazardGreybox.AddQuad(room, "Lake", new Vector3(59.7f, -8.15f, 0f), new Vector3(3.9f, 0.85f, 1f), LakeColor, 0);
        HazardGreybox.AddQuad(room, "LakeDeep", new Vector3(59.7f, -10.2f, 0f), new Vector3(4.2f, 3.2f, 1f), LakeColor, 0);
        chasm = CreateChasmPit(room, new Vector3(59.7f, -9.35f, 0f));

        AddAqueductSegment(room, "AqueductWest", new Vector3(42.5f, 0.95f, 0f), 8.5f);
        AddAqueductSegment(room, "AqueductMid", new Vector3(52.2f, 0.8f, 0f), 6.2f);
        AddAqueductSegment(room, "AqueductEast", new Vector3(62.8f, 1.05f, 0f), 7.4f);
        HazardGreybox.AddQuad(room, "AqueductBreak", new Vector3(47.6f, 0.15f, 0f), new Vector3(1.1f, 1.4f, 1f), AqueductColor, 2);

        hubLedge = AddSolid(
            room,
            "BeatificLedge",
            new Vector3(48.5f, -0.85f, 0f),
            new Vector2(5.4f, 0.5f),
            LedgeColor,
            2,
            true
        ).transform;

        drawbridge = CreateDrawbridge(room, new Vector3(67.6f, 0.55f, 0f));
        AddSolid(room, "DrawbridgeGate", new Vector3(68.7f, -0.1f, 0f), new Vector2(0.7f, 15.4f), LockColor, 2, true);

        AddDoorFrame(room, "DoorFrameWest", new Vector3(35.05f, -6.15f, 0f), new Vector2(0.28f, 2.9f));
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
        GameObject dummy = new GameObject("R02_Dummy");
        dummy.transform.SetParent(parent, false);
        dummy.transform.position = position;
        dummy.transform.localScale = new Vector3(0.95f, 1.45f, 1f);

        SpriteRenderer renderer = dummy.AddComponent<SpriteRenderer>();
        renderer.sprite = HazardGreybox.WhiteSprite();
        renderer.color = DummyColor;
        renderer.sortingOrder = 3;

        BoxCollider2D box = dummy.AddComponent<BoxCollider2D>();
        box.size = Vector2.one;
        box.isTrigger = true;
        return dummy.AddComponent<DummyTarget>();
    }

    private static void CreateDirgePillar(Transform parent, string name, Vector3 position, float height)
    {
        AddSolid(parent, name, position, new Vector2(0.7f, height), DirgeColor, 2, true);
        HazardGreybox.AddQuad(
            parent,
            name + "Band",
            parent.InverseTransformPoint(position + new Vector3(0f, 0.35f, 0f)),
            new Vector3(0.95f, 0.22f, 1f),
            DirgeBand,
            3
        );
        HazardGreybox.AddQuad(
            parent,
            name + "Cap",
            parent.InverseTransformPoint(position + new Vector3(0f, height * 0.5f - 0.12f, 0f)),
            new Vector3(0.55f, 0.28f, 1f),
            DirgeBand,
            3
        );
    }

    private static Transform CreateChasmPit(Transform parent, Vector3 position)
    {
        GameObject pit = new GameObject("R03_ChasmPit");
        pit.transform.SetParent(parent, false);
        pit.transform.position = position;

        BoxCollider2D box = pit.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(3.2f, 2.6f);
        pit.AddComponent<HazardVolume>();
        pit.AddComponent<PitHazard>();
        return pit.transform;
    }

    private static Transform CreateDrawbridge(Transform parent, Vector3 position)
    {
        GameObject bridge = new GameObject("R03_DrawbridgeRaised");
        bridge.transform.SetParent(parent, false);
        bridge.transform.position = position;

        HazardGreybox.AddQuad(bridge.transform, "Deck", Vector3.zero, new Vector3(3.6f, 0.45f, 1f), BridgeColor, 3);
        HazardGreybox.AddQuad(bridge.transform, "ChainLeft", new Vector3(-1.3f, 1.3f, 0f), new Vector3(0.12f, 2.4f, 1f), WallColor, 3);
        HazardGreybox.AddQuad(bridge.transform, "ChainRight", new Vector3(1.3f, 1.3f, 0f), new Vector3(0.12f, 2.4f, 1f), WallColor, 3);
        HazardGreybox.AddQuad(bridge.transform, "Lock", new Vector3(0f, 0.45f, 0f), new Vector3(0.4f, 0.4f, 1f), LockColor, 4);
        return bridge.transform;
    }

    private static void AddAqueductSegment(Transform parent, string name, Vector3 position, float width)
    {
        HazardGreybox.AddQuad(parent, name, parent.InverseTransformPoint(position), new Vector3(width, 0.55f, 1f), AqueductColor, 2);
        HazardGreybox.AddQuad(
            parent,
            name + "Arch",
            parent.InverseTransformPoint(position + new Vector3(0f, -0.7f, 0f)),
            new Vector3(width * 0.72f, 0.28f, 1f),
            AqueductColor,
            2
        );
    }

    private static void AddDoorFrame(Transform parent, string name, Vector3 position, Vector2 size)
    {
        HazardGreybox.AddQuad(parent, name, parent.InverseTransformPoint(position), new Vector3(size.x, size.y, 1f), DoorColor, 3);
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
