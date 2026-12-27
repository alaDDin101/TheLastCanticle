using System.Collections.Generic;
using System.IO;
using SuperTiled2Unity;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

/// <summary>
/// Editor playtest for imported First Breach Tiled rooms.
/// Loads one .tmx prefab at a time, builds Ground colliders from Collision/OneWay,
/// and lets the existing player walk the layout.
/// </summary>
[DefaultExecutionOrder(100)]
public class TiledRoomPlaytest : MonoBehaviour
{
    public const string SceneName = "TiledRoomPlaytest";
    private const string MapFolder = "Assets/TheLastCanticle/TiledMaps";
    private const int GroundLayer = 6;
    private const float CameraSize = 7.5f;

    private readonly List<string> mapPaths = new List<string>();
    private int mapIndex;
    private GameObject currentMap;
    private GameObject worldRoot;
    private string currentRoomId = "R01";
    private GameObject galleryRoot;
    private bool galleryMode;
    private Transform player;
    private Rigidbody2D playerBody;
    private PlayerHealth health;
    private PlayerSafeGround safeGround;
    private CameraFollow cameraFollow;
    private Camera cam;
    private Material playtestMaterial;
    private Sprite debugTileSprite;
    private string status = "Loading";
    private int debugSpriteCount;
    private bool jumpRequested;
    private float jumpBufferTimer;
    private float jumpedFlash;
    private float cachedMoveX;
    private float moveTapTimer;
    private float moveTapDirection;
    private PlayerMovement movement;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Boot()
    {
        if (SceneManager.GetActiveScene().name != SceneName)
        {
            return;
        }

        if (FindAnyObjectByType<TiledRoomPlaytest>() != null)
        {
            return;
        }

        new GameObject("TiledRoomPlaytest").AddComponent<TiledRoomPlaytest>();
    }

    private void Awake()
    {
        HideCopiedTestRoomDressing();
        CollectMaps();
        ResolvePlayer();
        EnsureWorldLoaded();
        PrepareWorld();
        SpawnInRoom("R01");
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || mapPaths.Count == 0)
        {
            return;
        }

        if (keyboard.tabKey.wasPressedThisFrame || keyboard.gKey.wasPressedThisFrame)
        {
            if (galleryMode)
            {
                HideGallery();
                SpawnInRoom(currentRoomId);
            }
            else
            {
                ShowGallery();
            }

            return;
        }

        if (galleryMode)
        {
            FitGalleryCamera();
            return;
        }

        if (keyboard.rightBracketKey.wasPressedThisFrame || keyboard.eKey.wasPressedThisFrame)
        {
            LoadMap(mapIndex + 1, "in");
        }
        else if (keyboard.leftBracketKey.wasPressedThisFrame || keyboard.qKey.wasPressedThisFrame)
        {
            LoadMap(mapIndex - 1, "in");
        }
        else if (keyboard.rKey.wasPressedThisFrame)
        {
            SpawnInRoom(currentRoomId);
        }

        if (keyboard.spaceKey.wasPressedThisFrame
            || keyboard.wKey.wasPressedThisFrame
            || keyboard.upArrowKey.wasPressedThisFrame)
        {
            jumpRequested = true;
            jumpBufferTimer = 0.18f;
        }

        if (jumpBufferTimer > 0f)
        {
            jumpRequested = true;
            jumpBufferTimer -= Time.deltaTime;
        }

        if (jumpedFlash > 0f)
        {
            jumpedFlash -= Time.deltaTime;
        }

        cachedMoveX = 0f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
        {
            cachedMoveX -= 1f;
        }

        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
        {
            cachedMoveX += 1f;
        }

        if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
        {
            moveTapDirection = -1f;
            moveTapTimer = 0.9f;
        }
        else if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
        {
            moveTapDirection = 1f;
            moveTapTimer = 0.9f;
        }

        if (Mathf.Abs(cachedMoveX) < 0.01f && moveTapTimer > 0f)
        {
            cachedMoveX = moveTapDirection;
        }

        moveTapTimer -= Time.deltaTime;
        if (movement != null)
        {
            movement.enabled = false;
        }

        if (!galleryMode)
        {
            ForceCameraOnPlayer();
        }
    }

    private void FixedUpdate()
    {
        if (!galleryMode)
        {
            DrivePlaytestMove();
        }
    }

    private void LateUpdate()
    {
        if (galleryMode)
        {
            FitGalleryCamera();
        }
        else
        {
            ForceCameraOnPlayer();
        }
    }

    private void OnGUI()
    {
        const int pad = 12;
        GUI.Box(new Rect(pad, pad, 760f, 100f), string.Empty);
        GUI.Label(new Rect(pad + 10, pad + 8, 740f, 22f), "Tiled room playtest  " + status);
        GUI.Label(new Rect(pad + 10, pad + 30, 740f, 22f), "A/D or arrows move    Space jump    Q / [ previous    E / ] next    R reload    Tab gallery");
        GUI.Label(new Rect(pad + 10, pad + 52, 740f, 22f), galleryMode
            ? "Gallery only. Press Tab to play the current room."
            : "Walk, jump, or fall through edge openings. No button press. Side walls, ceiling, and floor portals only.");
        string playerPos = player != null ? player.position.ToString("F1") : "none";
        GUI.Label(
            new Rect(pad + 10, pad + 74, 740f, 22f),
            galleryMode ? "Gallery  " + mapPaths.Count + " rooms" : "P " + playerPos + "  tiles " + debugSpriteCount
        );
    }

    public void LoadNextFromExit()
    {
        LoadMap(mapIndex + 1, "in");
    }

    public void TravelThroughDoor(string destRoom, string destDoor, string doorLabel)
    {
        if (string.IsNullOrEmpty(destRoom))
        {
            status = string.IsNullOrEmpty(doorLabel) ? "No further room" : doorLabel;
            Debug.Log("TiledRoomPlaytest door has no destination: " + doorLabel);
            return;
        }

        int destIndex = FindMapIndex(destRoom);
        if (destIndex < 0)
        {
            status = "Missing room " + destRoom;
            Debug.LogError("TiledRoomPlaytest missing destination room " + destRoom);
            return;
        }

        Debug.Log("TiledRoomPlaytest door " + doorLabel + " -> " + destRoom + "/" + destDoor);
        SpawnInRoom(destRoom);
    }

    public void TravelThroughPortal(TiledEdgePortal source)
    {
        if (source == null || string.IsNullOrEmpty(source.TargetRoom) || source.TargetRoom == "ASCENT")
        {
            status = "No further room";
            return;
        }

        GameObject destMap = FindRoomMap(source.TargetRoom);
        if (destMap == null)
        {
            status = "Missing room " + source.TargetRoom;
            Debug.LogError("TiledRoomPlaytest missing destination room " + source.TargetRoom);
            return;
        }

        TiledEdgePortal arrival = TiledEdgePortals.FindArrivalPortal(destMap, source.TargetRoom, source);
        Vector3 spawn = arrival != null ? arrival.GetInsideSpawn() : FindSpawn(destMap);
        Vector2 velocity = playerBody != null ? playerBody.linearVelocity : Vector2.zero;
        if (source.Edge == "west")
        {
            velocity.x = Mathf.Min(velocity.x, -2f);
        }
        else if (source.Edge == "east")
        {
            velocity.x = Mathf.Max(velocity.x, 2f);
        }
        else if (source.Edge == "ceiling")
        {
            velocity.y = Mathf.Max(velocity.y, 2f);
        }
        else if (source.Edge == "floor")
        {
            velocity.y = Mathf.Min(velocity.y, -2f);
        }

        currentRoomId = source.TargetRoom;
        currentMap = destMap;
        mapIndex = Mathf.Max(0, FindMapIndex(currentRoomId));
        PlacePlayer(spawn);
        if (playerBody != null)
        {
            playerBody.linearVelocity = velocity;
        }

        if (arrival != null)
        {
            arrival.IgnoreBriefly();
        }

        source.IgnoreBriefly();
        ApplyCamera(destMap);
        ForceCameraOnPlayer();
        status = destMap.name + "  via " + source.name;
        Debug.Log("TiledRoomPlaytest portal " + source.RoomId + "/" + source.name + " -> " + source.TargetRoom);
    }

    private void ShowGallery()
    {
        galleryMode = true;
        SetPlayerSimulated(false);
        if (worldRoot != null)
        {
            worldRoot.SetActive(false);
        }
        else if (currentMap != null)
        {
            currentMap.SetActive(false);
        }

        if (player != null)
        {
            player.gameObject.SetActive(false);
        }

        if (galleryRoot != null)
        {
            Destroy(galleryRoot);
        }

        galleryRoot = new GameObject("RoomGallery");
        const int columns = 6;
        const float cellWidth = 8.6f;
        const float cellHeight = 5.4f;
        Material material = GetPlaytestMaterial();

        for (int i = 0; i < mapPaths.Count; i++)
        {
            Sprite preview = LoadPreviewSprite(mapPaths[i]);
            GameObject card = new GameObject(Path.GetFileNameWithoutExtension(mapPaths[i]));
            card.transform.SetParent(galleryRoot.transform, false);
            int column = i % columns;
            int row = i / columns;
            card.transform.position = new Vector3(column * cellWidth, -row * cellHeight, 0f);

            SpriteRenderer renderer = card.AddComponent<SpriteRenderer>();
            renderer.sprite = preview;
            renderer.sortingOrder = 10;
            if (material != null)
            {
                renderer.sharedMaterial = material;
            }

            if (preview != null)
            {
                float width = Mathf.Max(0.01f, preview.bounds.size.x);
                float height = Mathf.Max(0.01f, preview.bounds.size.y);
                float scale = Mathf.Min((cellWidth - 0.7f) / width, (cellHeight - 0.7f) / height);
                card.transform.localScale = new Vector3(scale, scale, 1f);
            }
        }

        FitGalleryCamera();
        status = "All " + mapPaths.Count + " rooms";
        Debug.Log("TiledRoomPlaytest gallery showing " + mapPaths.Count + " rooms");
    }

    private void HideGallery()
    {
        galleryMode = false;
        if (galleryRoot != null)
        {
            Destroy(galleryRoot);
            galleryRoot = null;
        }

        if (worldRoot != null)
        {
            worldRoot.SetActive(true);
        }
        else if (currentMap != null)
        {
            currentMap.SetActive(true);
        }
    }

    private void FitGalleryCamera()
    {
        if (cam == null)
        {
            cam = FindPlayCamera();
        }

        if (cam == null)
        {
            return;
        }

        const int columns = 6;
        const int rows = 4;
        const float cellWidth = 8.6f;
        const float cellHeight = 5.4f;
        float galleryWidth = columns * cellWidth;
        float galleryHeight = rows * cellHeight;
        float aspect = Mathf.Max(0.1f, cam.aspect);
        float sizeForHeight = galleryHeight * 0.5f + 1.8f;
        float sizeForWidth = (galleryWidth * 0.5f + 1.8f) / aspect;

        cam.orthographic = true;
        cam.orthographicSize = Mathf.Max(sizeForHeight, sizeForWidth);
        cam.backgroundColor = new Color(0.04f, 0.05f, 0.08f, 1f);
        cam.transform.position = new Vector3(
            (columns - 1) * cellWidth * 0.5f,
            -(rows - 1) * cellHeight * 0.5f,
            -10f
        );
        if (cameraFollow != null)
        {
            cameraFollow.enabled = false;
        }
    }

    private static Sprite LoadPreviewSprite(string mapPath)
    {
#if UNITY_EDITOR
        string fileName = Path.GetFileNameWithoutExtension(mapPath);
        string roomId = fileName.Length >= 3 ? fileName.Substring(0, 3) : fileName;
        string previewPath = "Assets/TheLastCanticle/TiledMaps/previews/" + roomId + "-preview.png";
        Sprite sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(previewPath);
        if (sprite != null)
        {
            return sprite;
        }

        Object[] assets = UnityEditor.AssetDatabase.LoadAllAssetsAtPath(previewPath);
        for (int i = 0; i < assets.Length; i++)
        {
            Sprite found = assets[i] as Sprite;
            if (found != null)
            {
                return found;
            }
        }
#endif
        return null;
    }

    private void CollectMaps()
    {
        mapPaths.Clear();
#if UNITY_EDITOR
        string[] guids = UnityEditor.AssetDatabase.FindAssets("t:GameObject", new[] { MapFolder });
        for (int i = 0; i < guids.Length; i++)
        {
            string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guids[i]);
            if (path.EndsWith(".tmx"))
            {
                mapPaths.Add(path);
            }
        }
#endif
        mapPaths.Sort();
    }

    private void LoadMap(int index)
    {
        LoadMap(index, "in");
    }

    private void LoadMap(int index, string arriveDoorId)
    {
        if (mapPaths.Count == 0)
        {
            status = "No .tmx maps found in " + MapFolder;
            return;
        }

        mapIndex = (index % mapPaths.Count + mapPaths.Count) % mapPaths.Count;
        string roomId = TiledRoomGraph.RoomIdFromName(Path.GetFileNameWithoutExtension(mapPaths[mapIndex]));
        SpawnInRoom(roomId);
    }

    private void EnsureWorldLoaded()
    {
        worldRoot = GameObject.Find("TiledRoomEditRoot");
        if (worldRoot != null)
        {
            worldRoot.SetActive(true);
            return;
        }

        worldRoot = new GameObject("TiledRoomEditRoot");
        string csvPath = Path.Combine(Directory.GetCurrentDirectory(), "Assets/TheLastCanticle/TiledMaps/world-layout-v4.csv");
        if (!File.Exists(csvPath))
        {
            Debug.LogError("Missing world-layout-v4.csv");
            return;
        }

        string[] lines = File.ReadAllLines(csvPath);
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                continue;
            }

            string[] cols = SplitCsv(lines[i]);
            string roomId = cols[0];
            string fileName = cols[1];
            float height = float.Parse(cols[3], System.Globalization.CultureInfo.InvariantCulture);
            float worldX = float.Parse(cols[4], System.Globalization.CultureInfo.InvariantCulture);
            float worldY = float.Parse(cols[5], System.Globalization.CultureInfo.InvariantCulture);
            GameObject prefab = LoadMapPrefab(MapFolder + "/" + fileName);
            if (prefab == null)
            {
                Debug.LogError("Missing v4 room prefab: " + fileName);
                continue;
            }

            GameObject roomRoot = new GameObject(roomId);
            roomRoot.transform.SetParent(worldRoot.transform, false);
            roomRoot.transform.position = new Vector3(worldX, worldY, 0f);
            GameObject instance = Instantiate(prefab);
            instance.name = Path.GetFileNameWithoutExtension(fileName);
            instance.transform.SetParent(roomRoot.transform, false);
            instance.transform.localPosition = new Vector3(0f, height, 0f);
        }
    }

    private void PrepareWorld()
    {
        if (worldRoot == null)
        {
            return;
        }

        for (int i = 0; i < worldRoot.transform.childCount; i++)
        {
            Transform roomRoot = worldRoot.transform.GetChild(i);
            SuperMap superMap = roomRoot.GetComponentInChildren<SuperMap>(true);
            if (superMap == null)
            {
                continue;
            }

            PrepareMap(superMap.gameObject);
        }
    }

    private void SpawnInRoom(string roomId)
    {
        HideGallery();
        if (player != null)
        {
            player.gameObject.SetActive(true);
        }

        SetPlayerSimulated(false);
        GameObject map = FindRoomMap(roomId);
        if (map == null)
        {
            status = "Missing room " + roomId;
            SetPlayerSimulated(true);
            return;
        }

        currentRoomId = roomId;
        currentMap = map;
        mapIndex = Mathf.Max(0, FindMapIndex(roomId));
        Physics2D.SyncTransforms();
        Vector3 spawn = SnapSpawnToGround(FindSpawn(map));
        PlacePlayer(spawn);
        ApplyCamera(map);
        ForceCameraOnPlayer();
        Physics2D.SyncTransforms();
        SetPlayerSimulated(true);
        status = map.name + "  (" + (mapIndex + 1) + "/" + mapPaths.Count + ")";
        Debug.Log("TiledRoomPlaytest spawned in " + status + " player=" + (player != null ? player.position.ToString("F2") : "none"));
    }

    private GameObject FindRoomMap(string roomId)
    {
        if (worldRoot == null)
        {
            worldRoot = GameObject.Find("TiledRoomEditRoot");
        }

        if (worldRoot == null)
        {
            return null;
        }

        Transform roomRoot = worldRoot.transform.Find(roomId);
        if (roomRoot == null)
        {
            return null;
        }

        SuperMap superMap = roomRoot.GetComponentInChildren<SuperMap>(true);
        return superMap != null ? superMap.gameObject : roomRoot.gameObject;
    }

    private static string[] SplitCsv(string line)
    {
        var cols = new List<string>();
        bool quoted = false;
        string current = string.Empty;
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '"')
            {
                quoted = !quoted;
                continue;
            }

            if (c == ',' && !quoted)
            {
                cols.Add(current);
                current = string.Empty;
                continue;
            }

            current += c;
        }

        cols.Add(current);
        return cols.ToArray();
    }

    private static GameObject LoadMapPrefab(string path)
    {
#if UNITY_EDITOR
        return UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
#else
        return null;
#endif
    }

    private void PrepareMap(GameObject map)
    {
        ApplyPlaytestMaterials(map);
        BuildSpriteVisuals(map);

        Tilemap[] tilemaps = map.GetComponentsInChildren<Tilemap>(true);
        for (int i = 0; i < tilemaps.Length; i++)
        {
            Tilemap tilemap = tilemaps[i];
            string layerName = tilemap.gameObject.name;
            if (layerName == "Collision")
            {
                AddSolidCollider(tilemap);
            }
            else if (layerName == "OneWay")
            {
                AddOneWayCollider(tilemap);
            }
            else if (layerName == "Hazards")
            {
                AddHazardCollider(tilemap);
            }
        }

        DisableImportedObjectColliders(map);
        TiledEdgePortals.Decorate(map, TiledRoomGraph.RoomIdFromName(map.name), this);
    }

    private static void DisableImportedObjectColliders(GameObject map)
    {
        SuperObject[] objects = map.GetComponentsInChildren<SuperObject>(true);
        for (int i = 0; i < objects.Length; i++)
        {
            Collider2D[] colliders = objects[i].GetComponents<Collider2D>();
            for (int c = 0; c < colliders.Length; c++)
            {
                colliders[c].enabled = false;
            }
        }
    }

    private void ApplyPlaytestMaterials(GameObject map)
    {
        Material material = GetPlaytestMaterial();
        if (material == null)
        {
            return;
        }

        TilemapRenderer[] renderers = map.GetComponentsInChildren<TilemapRenderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].sharedMaterial = material;
            renderers[i].enabled = true;
        }
    }

    private Material GetPlaytestMaterial()
    {
        if (playtestMaterial != null)
        {
            return playtestMaterial;
        }

        SpriteRenderer source = null;
        if (player != null)
        {
            source = player.GetComponentInChildren<SpriteRenderer>();
        }

        if (source != null && source.sharedMaterial != null)
        {
            playtestMaterial = source.sharedMaterial;
            return playtestMaterial;
        }

        Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null)
        {
            shader = Shader.Find("Sprites/Default");
        }

        if (shader == null)
        {
            return null;
        }

        playtestMaterial = new Material(shader);
        return playtestMaterial;
    }

    private static void AddSolidCollider(Tilemap tilemap)
    {
        tilemap.gameObject.layer = GroundLayer;
        AddCellBoxes(tilemap, false, false);
    }

    private static void AddOneWayCollider(Tilemap tilemap)
    {
        tilemap.gameObject.layer = GroundLayer;
        AddCellBoxes(tilemap, false, true);

        PlatformEffector2D effector = tilemap.GetComponent<PlatformEffector2D>();
        if (effector == null)
        {
            effector = tilemap.gameObject.AddComponent<PlatformEffector2D>();
        }

        effector.useOneWay = true;
        effector.surfaceArc = 170f;
    }

    private static void AddHazardCollider(Tilemap tilemap)
    {
        AddCellBoxes(tilemap, true, false);
        if (tilemap.GetComponent<HazardVolume>() == null)
        {
            tilemap.gameObject.AddComponent<HazardVolume>();
        }

        if (tilemap.GetComponent<TiledHazardContact>() == null)
        {
            tilemap.gameObject.AddComponent<TiledHazardContact>();
        }
    }

    private static void AddCellBoxes(Tilemap tilemap, bool trigger, bool oneWay)
    {
        BoxCollider2D[] existing = tilemap.GetComponents<BoxCollider2D>();
        for (int i = 0; i < existing.Length; i++)
        {
            DestroyImmediate(existing[i]);
        }

        CompositeCollider2D existingComposite = tilemap.GetComponent<CompositeCollider2D>();
        if (existingComposite != null)
        {
            DestroyImmediate(existingComposite);
        }

        Rigidbody2D mapBody = tilemap.GetComponent<Rigidbody2D>();
        if (mapBody == null)
        {
            mapBody = tilemap.gameObject.AddComponent<Rigidbody2D>();
        }

        mapBody.bodyType = RigidbodyType2D.Static;
        mapBody.simulated = true;

        CompositeCollider2D composite = tilemap.gameObject.AddComponent<CompositeCollider2D>();
        composite.geometryType = CompositeCollider2D.GeometryType.Polygons;
        composite.generationType = CompositeCollider2D.GenerationType.Synchronous;
        composite.isTrigger = trigger;
        composite.usedByEffector = oneWay;

        Vector2 size = new Vector2(tilemap.cellSize.x, tilemap.cellSize.y);
        foreach (Vector3Int cell in tilemap.cellBounds.allPositionsWithin)
        {
            if (!tilemap.HasTile(cell))
            {
                continue;
            }

            BoxCollider2D box = tilemap.gameObject.AddComponent<BoxCollider2D>();
            box.offset = tilemap.GetCellCenterLocal(cell);
            box.size = size;
            box.isTrigger = trigger;
            box.usedByEffector = oneWay;
            box.compositeOperation = Collider2D.CompositeOperation.Merge;
        }
    }

    private static void EnsureTriggerBox(GameObject target)
    {
        BoxCollider2D box = target.GetComponent<BoxCollider2D>();
        if (box == null)
        {
            box = target.AddComponent<BoxCollider2D>();
        }

        box.isTrigger = true;
        SuperObject superObject = target.GetComponent<SuperObject>();
        if (superObject != null)
        {
            // SuperTiled2Unity stores object size in Tiled pixels.
            box.size = new Vector2(
                Mathf.Max(0.5f, superObject.m_Width / 32f),
                Mathf.Max(0.5f, superObject.m_Height / 32f)
            );
        }
        else if (box.size.sqrMagnitude < 0.01f)
        {
            box.size = new Vector2(2f, 4f);
        }
    }

    private Vector3 FindArriveSpawn(GameObject map, string arriveDoorId)
    {
        Transform doorTransform = TiledRoomDoors.FindDoor(map, arriveDoorId);
        if (doorTransform != null)
        {
            TiledRoomDoor door = doorTransform.GetComponent<TiledRoomDoor>();
            if (door != null)
            {
                return door.GetArrivePosition();
            }

            return doorTransform.position + new Vector3(1.4f, 0.2f, 0f);
        }

        return FindSpawn(map);
    }

    private int FindMapIndex(string roomId)
    {
        for (int i = 0; i < mapPaths.Count; i++)
        {
            string fileName = Path.GetFileNameWithoutExtension(mapPaths[i]);
            if (TiledRoomGraph.RoomIdFromName(fileName) == roomId)
            {
                return i;
            }
        }

        return -1;
    }

    private Vector3 FindSpawn(GameObject map)
    {
        Transform spawn = FindNamed(map.transform, "PlayerSpawn");
        if (spawn != null)
        {
            SuperObject superObject = spawn.GetComponent<SuperObject>();
            if (superObject != null)
            {
                // SuperTiled2Unity stores the Tiled top-left and flips Y, so the rect extends downward.
                float width = superObject.m_Width / 32f;
                float height = superObject.m_Height / 32f;
                return spawn.position + new Vector3(width * 0.5f, -height * 0.5f, 0f);
            }

            return spawn.position + new Vector3(0f, 0.6f, 0f);
        }

        return new Vector3(2f, 2f, 0f);
    }

    private static Vector3 SnapSpawnToGround(Vector3 spawn)
    {
        RaycastHit2D hit = Physics2D.Raycast(
            spawn + Vector3.up * 0.35f,
            Vector2.down,
            8f,
            1 << GroundLayer
        );
        if (hit.collider != null)
        {
            return new Vector3(spawn.x, hit.point.y + 0.85f, 0f);
        }

        hit = Physics2D.Raycast(
            spawn + Vector3.up * 2f,
            Vector2.down,
            24f,
            1 << GroundLayer
        );
        if (hit.collider != null)
        {
            return new Vector3(spawn.x, hit.point.y + 0.85f, 0f);
        }

        return spawn;
    }

    private void BuildSpriteVisuals(GameObject map)
    {
        Material material = GetPlaytestMaterial();
        Sprite sprite = GetDebugTileSprite();
        debugSpriteCount = 0;
        Tilemap[] tilemaps = map.GetComponentsInChildren<Tilemap>(true);
        for (int i = 0; i < tilemaps.Length; i++)
        {
            Tilemap tilemap = tilemaps[i];
            TilemapRenderer tilemapRenderer = tilemap.GetComponent<TilemapRenderer>();
            int sortingOrder = SortingOrderForLayer(tilemap.gameObject.name);
            Color color = ColorForLayer(tilemap.gameObject.name);

            GameObject visualRoot = new GameObject(tilemap.gameObject.name + "_Sprites");
            visualRoot.transform.SetParent(map.transform, false);

            foreach (Vector3Int cell in tilemap.cellBounds.allPositionsWithin)
            {
                if (!tilemap.HasTile(cell))
                {
                    continue;
                }

                GameObject tileObject = new GameObject("Tile");
                tileObject.transform.SetParent(visualRoot.transform, false);
                tileObject.transform.position = tilemap.GetCellCenterWorld(cell);
                tileObject.transform.localScale = new Vector3(tilemap.cellSize.x, tilemap.cellSize.y, 1f);

                SpriteRenderer renderer = tileObject.AddComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.color = color;
                renderer.sortingOrder = sortingOrder;
                if (material != null)
                {
                    renderer.sharedMaterial = material;
                }

                debugSpriteCount++;
            }

            if (tilemapRenderer != null)
            {
                tilemapRenderer.enabled = false;
            }
        }
    }

    private Sprite GetDebugTileSprite()
    {
        if (debugTileSprite != null)
        {
            return debugTileSprite;
        }

        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        texture.filterMode = FilterMode.Point;
        debugTileSprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        return debugTileSprite;
    }

    private static Color ColorForLayer(string layerName)
    {
        if (layerName == "Collision")
        {
            return new Color(0.72f, 0.62f, 0.48f, 1f);
        }

        if (layerName == "OneWay")
        {
            return new Color(0.35f, 0.75f, 0.85f, 1f);
        }

        if (layerName == "Hazards")
        {
            return new Color(0.85f, 0.25f, 0.2f, 1f);
        }

        return new Color(0.12f, 0.14f, 0.2f, 1f);
    }

    private static int SortingOrderForLayer(string layerName)
    {
        if (layerName == "Collision")
        {
            return 2;
        }

        if (layerName == "OneWay")
        {
            return 3;
        }

        if (layerName == "Hazards")
        {
            return 4;
        }

        return 0;
    }

    private void ForceCameraOnPlayer()
    {
        if (cam == null)
        {
            cam = FindPlayCamera();
        }

        if (cam == null || player == null)
        {
            return;
        }

        cam.orthographic = true;
        cam.orthographicSize = CameraSize;
        cam.transform.position = new Vector3(player.position.x, player.position.y + 1.15f, -10f);
    }

    private void DrivePlaytestMove()
    {
        if (playerBody == null || !playerBody.simulated)
        {
            jumpRequested = false;
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            jumpRequested = false;
            return;
        }

        float x = cachedMoveX;

        float y = playerBody.linearVelocity.y;
        bool grounded = movement != null && movement.IsGrounded();
        if (jumpRequested && grounded)
        {
            y = 15.4f;
            jumpRequested = false;
            jumpBufferTimer = 0f;
            jumpedFlash = 0.8f;
        }

        playerBody.linearVelocity = new Vector2(x * 8f, y);
    }

    private void PlacePlayer(Vector3 spawn)
    {
        ResolvePlayer();
        if (player == null)
        {
            return;
        }

        player.position = spawn;
        if (playerBody != null)
        {
            playerBody.position = spawn;
            playerBody.linearVelocity = Vector2.zero;
            playerBody.angularVelocity = 0f;
        }

        SpriteRenderer[] playerRenderers = player.GetComponentsInChildren<SpriteRenderer>(true);
        for (int i = 0; i < playerRenderers.Length; i++)
        {
            playerRenderers[i].sortingOrder = 20;
        }

        if (health != null)
        {
            health.SetRespawnPoint(spawn);
        }
    }

    private void ApplyCamera(GameObject map)
    {
        if (cam == null)
        {
            cam = FindPlayCamera();
        }

        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = CameraSize;
            cam.backgroundColor = new Color(0.04f, 0.05f, 0.08f, 1f);
        }

        Vector2 min;
        Vector2 max;
        GetMapBounds(map, out min, out max);

        if (cameraFollow == null)
        {
            cameraFollow = FindAnyObjectByType<CameraFollow>();
        }

        if (cameraFollow != null)
        {
            cameraFollow.SetRoomBounds(min, max);
            cameraFollow.enabled = false;
        }

        if (safeGround != null)
        {
            safeGround.ResetForRoom(player != null ? player.position : Vector3.zero, min.y - 4f);
        }
    }

    private static void GetMapBounds(GameObject map, out Vector2 min, out Vector2 max)
    {
        Tilemap[] tilemaps = map.GetComponentsInChildren<Tilemap>(true);
        bool hasBounds = false;
        Bounds combined = new Bounds();
        for (int i = 0; i < tilemaps.Length; i++)
        {
            Tilemap tilemap = tilemaps[i];
            tilemap.CompressBounds();
            Bounds local = tilemap.localBounds;
            Vector3 worldMin = tilemap.transform.TransformPoint(local.min);
            Vector3 worldMax = tilemap.transform.TransformPoint(local.max);
            Bounds world = new Bounds();
            world.SetMinMax(
                Vector3.Min(worldMin, worldMax),
                Vector3.Max(worldMin, worldMax)
            );
            if (!hasBounds)
            {
                combined = world;
                hasBounds = true;
            }
            else
            {
                combined.Encapsulate(world);
            }
        }

        if (!hasBounds)
        {
            SuperMap superMap = map.GetComponent<SuperMap>();
            float width = superMap != null ? superMap.m_Width : 50f;
            float height = superMap != null ? superMap.m_Height : 22f;
            min = new Vector2(0f, -height);
            max = new Vector2(width, 0f);
            return;
        }

        min = combined.min;
        max = combined.max;
    }

    private static Camera FindPlayCamera()
    {
        if (Camera.main != null)
        {
            return Camera.main;
        }

        CameraFollow follow = FindAnyObjectByType<CameraFollow>();
        if (follow != null)
        {
            Camera followCamera = follow.GetComponent<Camera>();
            if (followCamera != null)
            {
                return followCamera;
            }
        }

        return FindAnyObjectByType<Camera>();
    }

    private void ResolvePlayer()
    {
        GameObject playerObject = GameObject.Find("Player");
        if (playerObject == null)
        {
            return;
        }

        player = playerObject.transform;
        playerBody = playerObject.GetComponent<Rigidbody2D>();
        health = playerObject.GetComponent<PlayerHealth>();
        safeGround = playerObject.GetComponent<PlayerSafeGround>();
        movement = playerObject.GetComponent<PlayerMovement>();
        cameraFollow = FindAnyObjectByType<CameraFollow>();
        cam = FindPlayCamera();
        GreyboxPlayerFeedback.Attach(playerObject);
    }

    private void SetPlayerSimulated(bool simulated)
    {
        if (playerBody != null)
        {
            playerBody.simulated = simulated;
        }
    }

    private static Transform FindNamed(Transform root, string name)
    {
        if (root.name == name)
        {
            return root;
        }

        for (int i = 0; i < root.childCount; i++)
        {
            Transform found = FindNamed(root.GetChild(i), name);
            if (found != null)
            {
                return found;
            }
        }

        return null;
    }

    private static void HideEditModeRooms()
    {
        GameObject editRoot = GameObject.Find("TiledRoomEditRoot");
        if (editRoot != null)
        {
            editRoot.SetActive(false);
        }
    }

    private static void HideCopiedTestRoomDressing()
    {
        string[] hideNames =
        {
            "Environment",
            "DummyTarget",
            "SpikeHazard",
            "PitHazard"
        };

        for (int i = 0; i < hideNames.Length; i++)
        {
            GameObject found = GameObject.Find(hideNames[i]);
            if (found != null)
            {
                found.SetActive(false);
            }
        }
    }
}
