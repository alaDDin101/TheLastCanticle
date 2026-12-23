using UnityEngine;

/// <summary>
/// Builds the throwaway greybox rooms used to prove transitions: two
/// horizontal rooms and one vertical room stacked above the hub.
/// </summary>
public static class RoomGreybox
{
    public static readonly Color RoomAFloor = new Color(0.72f, 0.52f, 0.38f, 1f);
    public static readonly Color RoomBFloor = new Color(0.42f, 0.52f, 0.62f, 1f);
    public static readonly Color RoomCFloor = new Color(0.40f, 0.58f, 0.46f, 1f);
    public static readonly Color WallColor = new Color(0.22f, 0.18f, 0.2f, 1f);
    public static readonly Color DoorColor = new Color(1f, 0.5f, 0.1f, 1f);
    public static readonly Color PlatformColor = new Color(0.55f, 0.58f, 0.66f, 1f);

    public struct BuiltRooms
    {
        public RoomArea RoomA;
        public RoomArea RoomB;
        public RoomArea RoomC;
        public RoomDoor DoorAToB;
        public RoomDoor DoorBToA;
        public RoomDoor DoorBToC;
        public RoomDoor DoorCToB;
        public Transform SpawnA;
        public Transform SpawnBFromA;
        public Transform SpawnBFromC;
        public Transform SpawnCFromB;
        public Transform ArrivalAFromB;
    }

    public static BuiltRooms Build(Transform parent)
    {
        BuiltRooms built = new BuiltRooms();

        built.RoomA = CreateRoom(
            parent,
            "RoomA",
            new Vector2(-28.5f, -8.6f),
            new Vector2(-3.5f, 8.4f),
            new Vector3(-20f, -6.62f, 0f),
            -11f
        );
        built.RoomB = CreateRoom(
            parent,
            "RoomB",
            new Vector2(3.5f, -8.6f),
            new Vector2(28.5f, 8.4f),
            new Vector3(6.4f, -6.62f, 0f),
            -11f
        );
        built.RoomC = CreateRoom(
            parent,
            "RoomC",
            new Vector2(3.5f, 10.2f),
            new Vector2(28.5f, 27.2f),
            new Vector3(12.2f, 12.18f, 0f),
            8.4f
        );

        BuildRoomAShell(built.RoomA.transform);
        BuildRoomBShell(built.RoomB.transform);
        BuildRoomCShell(built.RoomC.transform);

        built.SpawnA = CreateSpawn(built.RoomA.transform, "SpawnA", new Vector3(-20f, -6.62f, 0f));
        built.ArrivalAFromB = CreateSpawn(built.RoomA.transform, "ArrivalAFromB", new Vector3(-6.4f, -6.62f, 0f));
        built.SpawnBFromA = CreateSpawn(built.RoomB.transform, "SpawnBFromA", new Vector3(6.4f, -6.62f, 0f));
        built.SpawnBFromC = CreateSpawn(built.RoomB.transform, "SpawnBFromC", new Vector3(16f, 5.94f, 0f));
        built.SpawnCFromB = CreateSpawn(built.RoomC.transform, "SpawnCFromB", new Vector3(12.2f, 12.18f, 0f));

        built.DoorAToB = CreateDoor(
            built.RoomA.transform,
            "DoorAToB",
            new Vector3(-4.05f, -6.15f, 0f),
            new Vector2(1.5f, 2.8f),
            built.RoomB,
            built.SpawnBFromA
        );
        built.DoorBToA = CreateDoor(
            built.RoomB.transform,
            "DoorBToA",
            new Vector3(4.05f, -6.15f, 0f),
            new Vector2(1.5f, 2.8f),
            built.RoomA,
            built.ArrivalAFromB
        );
        // Sit above a standing player on the Landing so arrival from C
        // and idle standing cannot fire B->C. Jumping still reaches it.
        built.DoorBToC = CreateDoor(
            built.RoomB.transform,
            "DoorBToC",
            new Vector3(16f, 7.7f, 0f),
            new Vector2(2.0f, 1.5f),
            built.RoomC,
            built.SpawnCFromB
        );
        built.DoorCToB = CreateDoor(
            built.RoomC.transform,
            "DoorCToB",
            new Vector3(16f, 10.55f, 0f),
            new Vector2(3.2f, 3.0f),
            built.RoomB,
            built.SpawnBFromC
        );

        CreateDummy(built.RoomB.transform, new Vector3(20.5f, -6.62f, 0f));
        return built;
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

    private static void BuildRoomAShell(Transform room)
    {
        AddSolid(room, "Floor", new Vector3(-16f, -8f, 0f), new Vector2(25f, 1.2f), RoomAFloor, 1, true);
        AddSolid(room, "Ceiling", new Vector3(-16f, 8f, 0f), new Vector2(25f, 0.8f), WallColor, 1, true);
        AddSolid(room, "WallLeft", new Vector3(-28.2f, -0.4f, 0f), new Vector2(0.8f, 17.2f), WallColor, 1, true);
        AddSolid(room, "WallRightLower", new Vector3(-3.8f, -8.15f, 0f), new Vector2(0.8f, 1.5f), WallColor, 1, true);
        AddSolid(room, "WallRightUpper", new Vector3(-3.8f, 1.85f, 0f), new Vector2(0.8f, 12.3f), WallColor, 1, true);
        AddDoorFrame(room, "DoorFrameA", new Vector3(-4.05f, -6.15f, 0f), new Vector2(0.28f, 2.9f));
    }

    private static void BuildRoomBShell(Transform room)
    {
        AddSolid(room, "Floor", new Vector3(16f, -8f, 0f), new Vector2(25f, 1.2f), RoomBFloor, 1, true);
        AddSolid(room, "CeilingLeft", new Vector3(9.4f, 8f, 0f), new Vector2(11.8f, 0.8f), WallColor, 1, true);
        AddSolid(room, "CeilingRight", new Vector3(22.6f, 8f, 0f), new Vector2(11.8f, 0.8f), WallColor, 1, true);
        AddSolid(room, "WallLeftLower", new Vector3(3.8f, -8.15f, 0f), new Vector2(0.8f, 1.5f), WallColor, 1, true);
        AddSolid(room, "WallLeftUpper", new Vector3(3.8f, 1.85f, 0f), new Vector2(0.8f, 12.3f), WallColor, 1, true);
        AddSolid(room, "WallRight", new Vector3(28.2f, -0.4f, 0f), new Vector2(0.8f, 17.2f), WallColor, 1, true);

        AddSolid(room, "Climb1", new Vector3(10f, -5.2f, 0f), new Vector2(4.2f, 0.4f), PlatformColor, 2, true);
        AddSolid(room, "Climb2", new Vector3(16f, -2.6f, 0f), new Vector2(4.2f, 0.4f), PlatformColor, 2, true);
        AddSolid(room, "Climb3", new Vector3(22f, 0f, 0f), new Vector2(4.2f, 0.4f), PlatformColor, 2, true);
        AddSolid(room, "Climb4", new Vector3(16f, 2.6f, 0f), new Vector2(4.2f, 0.4f), PlatformColor, 2, true);
        AddSolid(room, "Landing", new Vector3(16f, 5.2f, 0f), new Vector2(5.2f, 0.4f), PlatformColor, 2, true);
        AddDoorFrame(room, "DoorFrameBLeft", new Vector3(4.05f, -6.15f, 0f), new Vector2(0.28f, 2.9f));
        AddDoorFrame(room, "DoorFrameBUp", new Vector3(16f, 7.2f, 0f), new Vector2(2.8f, 0.28f));
    }

    private static void BuildRoomCShell(Transform room)
    {
        AddSolid(room, "FloorLeft", new Vector3(8.95f, 10.8f, 0f), new Vector2(10.9f, 1.2f), RoomCFloor, 1, true);
        AddSolid(room, "FloorRight", new Vector3(23.05f, 10.8f, 0f), new Vector2(10.9f, 1.2f), RoomCFloor, 1, true);
        AddSolid(room, "Ceiling", new Vector3(16f, 26.8f, 0f), new Vector2(25f, 0.8f), WallColor, 1, true);
        AddSolid(room, "WallLeft", new Vector3(3.8f, 18.4f, 0f), new Vector2(0.8f, 17.2f), WallColor, 1, true);
        AddSolid(room, "WallRight", new Vector3(28.2f, 18.4f, 0f), new Vector2(0.8f, 17.2f), WallColor, 1, true);
        AddDoorFrame(room, "DoorFrameCDown", new Vector3(16f, 10.15f, 0f), new Vector2(2.8f, 0.28f));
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

    private static void CreateDummy(Transform parent, Vector3 position)
    {
        GameObject dummy = new GameObject("RoomDummy");
        dummy.transform.SetParent(parent, false);
        dummy.transform.position = position;
        dummy.transform.localScale = new Vector3(0.9f, 1.4f, 1f);

        SpriteRenderer renderer = dummy.AddComponent<SpriteRenderer>();
        renderer.sprite = HazardGreybox.WhiteSprite();
        renderer.color = new Color(0.75f, 0.28f, 0.32f, 1f);
        renderer.sortingOrder = 2;

        BoxCollider2D box = dummy.AddComponent<BoxCollider2D>();
        box.size = Vector2.one;
        dummy.AddComponent<DummyTarget>();
    }

    private static void AddDoorFrame(Transform parent, string name, Vector3 position, Vector2 size)
    {
        HazardGreybox.AddQuad(parent, name, parent.InverseTransformPoint(position), new Vector3(size.x, size.y, 1f), DoorColor, 3);
    }

    private static void AddSolid(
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
    }
}
