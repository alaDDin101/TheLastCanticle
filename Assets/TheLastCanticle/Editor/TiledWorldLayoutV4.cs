using System.Collections.Generic;
using System.Globalization;
using System.IO;
using SuperTiled2Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Places First Breach v4 rooms at world-layout-v4 coordinates.
/// SuperTiled2Unity room prefabs use a top-left origin, so each room root
/// sits at the CSV bottom-left and the prefab is offset up by room height.
/// </summary>
public static class TiledWorldLayoutV4
{
    public const string ScenePath = "Assets/TheLastCanticle/Scenes/TiledRoomPlaytest.unity";
    public const string MapFolder = "Assets/TheLastCanticle/TiledMaps";
    public const string LayoutCsv = "Assets/TheLastCanticle/TiledMaps/world-layout-v4.csv";
    public const string WorldRootName = "TiledRoomEditRoot";

    [MenuItem("Last Canticle/Rooms/Place V4 World Layout")]
    public static void PlaceFromMenu()
    {
        PlaceWorld(true);
    }

    public static GameObject PlaceWorld(bool frame)
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Tiled Rooms", "Stop Play mode before placing the v4 world layout.", "OK");
            return null;
        }

        EnsureSceneOpen();
        ClearExistingRooms();

        List<RoomLayout> rooms = ReadLayout();
        GameObject root = new GameObject(WorldRootName);
        var bounds = new List<RoomBounds>();

        for (int i = 0; i < rooms.Count; i++)
        {
            RoomLayout room = rooms[i];
            string mapPath = MapFolder + "/" + room.FileName;
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(mapPath);
            if (prefab == null)
            {
                Debug.LogError("Missing v4 room prefab: " + mapPath);
                continue;
            }

            GameObject roomRoot = new GameObject(room.RoomId);
            roomRoot.transform.SetParent(root.transform, false);
            roomRoot.transform.position = new Vector3(room.WorldX, room.WorldY, 0f);

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.name = Path.GetFileNameWithoutExtension(room.FileName);
            instance.transform.SetParent(roomRoot.transform, false);
            instance.transform.localPosition = new Vector3(0f, room.Height, 0f);

            bounds.Add(new RoomBounds
            {
                RoomId = room.RoomId,
                Min = new Vector2(room.WorldX, room.WorldY),
                Max = new Vector2(room.WorldX + room.Width, room.WorldY + room.Height)
            });
        }

        int overlapCount = CountOverlaps(bounds);
        int rendererOverlapCount = CountRendererOverlaps(root);
        if (overlapCount == 0 && rendererOverlapCount == 0 && bounds.Count == 24)
        {
            Debug.Log("TiledWorldLayoutV4 placed " + bounds.Count + " rooms with zero bounding-box overlap.");
        }
        else
        {
            Debug.LogError(
                "TiledWorldLayoutV4 placement issue: rooms=" + bounds.Count
                + " csvOverlaps=" + overlapCount
                + " rendererOverlaps=" + rendererOverlapCount
            );
        }

        Selection.activeGameObject = root;
        if (frame)
        {
            FrameObject(root);
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        SceneView.RepaintAll();
        return root;
    }

    public static void ClearExistingRooms()
    {
        DestroyIfFound(WorldRootName);
        DestroyIfFound("FirstBreachWorldV3");
        DestroyIfFound("FirstBreachWorldV4");
        DestroyIfFound("DoorMarkers");
        DestroyIfFound("DoorLinks");

        GameObject[] objects = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
        for (int i = 0; i < objects.Length; i++)
        {
            GameObject go = objects[i];
            if (go == null || go.transform.parent != null)
            {
                continue;
            }

            if (go.GetComponent<SuperMap>() != null
                || go.name.StartsWith("R0")
                || go.name.StartsWith("R1")
                || go.name.StartsWith("R2")
                || go.name.StartsWith("Door_"))
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }
    }

    private static int CountOverlaps(List<RoomBounds> bounds)
    {
        int overlaps = 0;
        for (int i = 0; i < bounds.Count; i++)
        {
            for (int j = i + 1; j < bounds.Count; j++)
            {
                if (Overlaps(bounds[i], bounds[j]))
                {
                    overlaps++;
                    Debug.LogError("Room overlap: " + bounds[i].RoomId + " and " + bounds[j].RoomId);
                }
            }
        }

        return overlaps;
    }

    private static int CountRendererOverlaps(GameObject root)
    {
        var bounds = new List<RoomBounds>();
        for (int i = 0; i < root.transform.childCount; i++)
        {
            Transform roomRoot = root.transform.GetChild(i);
            Renderer[] renderers = roomRoot.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
            {
                Debug.LogError("Room has no renderers: " + roomRoot.name);
                continue;
            }

            Bounds world = renderers[0].bounds;
            for (int r = 1; r < renderers.Length; r++)
            {
                world.Encapsulate(renderers[r].bounds);
            }

            bounds.Add(new RoomBounds
            {
                RoomId = roomRoot.name,
                Min = new Vector2(world.min.x, world.min.y),
                Max = new Vector2(world.max.x, world.max.y)
            });

            if (Mathf.Abs(roomRoot.position.x) < 0.001f && Mathf.Abs(roomRoot.position.y) < 0.001f)
            {
                Debug.LogError("Room placed at origin: " + roomRoot.name);
            }
        }

        return CountOverlaps(bounds);
    }

    private static bool Overlaps(RoomBounds a, RoomBounds b)
    {
        const float epsilon = 0.01f;
        return a.Min.x < b.Max.x - epsilon
            && a.Max.x > b.Min.x + epsilon
            && a.Min.y < b.Max.y - epsilon
            && a.Max.y > b.Min.y + epsilon;
    }

    public static List<RoomLayout> ReadLayout()
    {
        string path = Path.Combine(Directory.GetCurrentDirectory(), LayoutCsv.Replace('/', Path.DirectorySeparatorChar));
        string[] lines = File.ReadAllLines(path);
        var rooms = new List<RoomLayout>();
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                continue;
            }

            string[] cols = SplitCsv(lines[i]);
            rooms.Add(new RoomLayout
            {
                RoomId = cols[0],
                FileName = cols[1],
                Width = float.Parse(cols[2], CultureInfo.InvariantCulture),
                Height = float.Parse(cols[3], CultureInfo.InvariantCulture),
                WorldX = float.Parse(cols[4], CultureInfo.InvariantCulture),
                WorldY = float.Parse(cols[5], CultureInfo.InvariantCulture)
            });
        }

        return rooms;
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

    private static void DestroyIfFound(string name)
    {
        GameObject existing = GameObject.Find(name);
        if (existing != null)
        {
            UnityEngine.Object.DestroyImmediate(existing);
        }
    }

    private static void EnsureSceneOpen()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            EditorSceneManager.OpenScene(ScenePath);
        }
    }

    private static void FrameObject(GameObject target)
    {
        SceneView view = SceneView.lastActiveSceneView;
        if (view == null)
        {
            return;
        }

        Bounds bounds = new Bounds(target.transform.position, Vector3.one);
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>();
        for (int i = 0; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        view.orthographic = true;
        view.Frame(bounds, false);
    }

    public struct RoomLayout
    {
        public string RoomId;
        public string FileName;
        public float Width;
        public float Height;
        public float WorldX;
        public float WorldY;
    }

    private struct RoomBounds
    {
        public string RoomId;
        public Vector2 Min;
        public Vector2 Max;
    }
}
