using System.Collections.Generic;
using System.IO;
using SuperTiled2Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Development helper: load imported Tiled rooms into the Scene tab
/// without entering Play mode.
/// </summary>
public class TiledRoomSceneEditor : EditorWindow
{
    public const string ScenePath = "Assets/TheLastCanticle/Scenes/TiledRoomPlaytest.unity";
    public const string MapFolder = "Assets/TheLastCanticle/TiledMaps";
    public const string EditRootName = "TiledRoomEditRoot";

    private readonly List<string> mapPaths = new List<string>();
    private Vector2 scroll;
    private int selectedIndex;

    [MenuItem("Last Canticle/Rooms/Edit Rooms In Scene Tab")]
    public static void OpenWindow()
    {
        TiledRoomSceneEditor window = GetWindow<TiledRoomSceneEditor>("Tiled Rooms");
        window.minSize = new Vector2(360f, 420f);
        window.RefreshMaps();
        window.Show();
    }

    [MenuItem("Last Canticle/Rooms/Show All Rooms In Scene Tab")]
    public static void ShowAllRoomsMenu()
    {
        ShowAllRooms();
    }

    [MenuItem("Last Canticle/Rooms/Open Selected TMX Prefab")]
    public static void OpenSelectedPrefab()
    {
        string path = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (string.IsNullOrEmpty(path) || !path.EndsWith(".tmx"))
        {
            EditorUtility.DisplayDialog(
                "Tiled Rooms",
                "Select a .tmx room in Assets/TheLastCanticle/TiledMaps first.",
                "OK"
            );
            return;
        }

        OpenImportedMap(path);
    }

    private void OnEnable()
    {
        RefreshMaps();
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Edit First Breach rooms without Play mode", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Each room is a .tmx prefab, not a Unity scene. Show All places v4 rooms at world-layout-v4 coordinates with no overlap. Entries and exits are edge openings, not mid-room doors.",
            MessageType.Info
        );

        if (GUILayout.Button("Open TiledRoomPlaytest Scene"))
        {
            EnsurePlaytestSceneOpen();
        }

        if (GUILayout.Button("Show All 24 Rooms In Scene Tab"))
        {
            ShowAllRooms();
        }

        if (GUILayout.Button("Clear Loaded Rooms"))
        {
            ClearEditRoot();
        }

        EditorGUILayout.Space();
        scroll = EditorGUILayout.BeginScrollView(scroll);
        for (int i = 0; i < mapPaths.Count; i++)
        {
            string label = Path.GetFileNameWithoutExtension(mapPaths[i]);
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Toggle(selectedIndex == i, label, "Button"))
            {
                selectedIndex = i;
            }

            if (GUILayout.Button("Scene", GUILayout.Width(60f)))
            {
                selectedIndex = i;
                ShowRoom(mapPaths[i]);
            }

            if (GUILayout.Button("Prefab", GUILayout.Width(60f)))
            {
                OpenImportedMap(mapPaths[i]);
            }

            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndScrollView();
    }

    public static void ShowRoom(string mapPath)
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Tiled Rooms", "Stop Play mode before editing rooms in the Scene tab.", "OK");
            return;
        }

        EnsurePlaytestSceneOpen();
        ClearEditRoot();

        GameObject root = new GameObject(EditRootName);
        GameObject instance = InstantiateMap(mapPath, root.transform, Vector3.zero);
        if (instance == null)
        {
            return;
        }

        Selection.activeGameObject = instance;
        FrameObject(instance);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        SceneView.RepaintAll();
    }

    public static void ShowAllRooms()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Tiled Rooms", "Stop Play mode before editing rooms in the Scene tab.", "OK");
            return;
        }

        TiledWorldLayoutV4.PlaceWorld(true);
    }

    public static void ClearEditRoot()
    {
        GameObject root = GameObject.Find(EditRootName);
        if (root != null)
        {
            DestroyImmediate(root);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }
    }

    private static void CreateRoomTitle(GameObject map, string roomId)
    {
        GameObject titleObject = new GameObject("RoomTitle");
        titleObject.transform.SetParent(map.transform, true);
        SuperMap superMap = map.GetComponent<SuperMap>();
        float width = superMap != null ? superMap.m_Width : 50f;
        titleObject.transform.position = map.transform.position + new Vector3(width * 0.5f, 3.2f, 0f);
        titleObject.transform.localScale = Vector3.one;
        TextMesh text = titleObject.AddComponent<TextMesh>();
        text.text = string.IsNullOrEmpty(roomId) ? map.name : roomId + "  " + map.name.Substring(Mathf.Min(4, map.name.Length));
        text.fontSize = 64;
        text.characterSize = 0.28f;
        text.anchor = TextAnchor.LowerCenter;
        text.alignment = TextAlignment.Center;
        text.color = new Color(0.95f, 0.95f, 0.9f, 1f);
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
        {
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        if (font != null)
        {
            text.font = font;
        }

        MeshRenderer meshRenderer = titleObject.GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            if (font != null)
            {
                meshRenderer.sharedMaterial = font.material;
            }

            meshRenderer.sortingOrder = 26;
        }
    }

    private static GameObject InstantiateMap(string mapPath, Transform parent, Vector3 position)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(mapPath);
        if (prefab == null)
        {
            Debug.LogError("Could not load Tiled room prefab: " + mapPath);
            return null;
        }

        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.name = Path.GetFileNameWithoutExtension(mapPath);
        instance.transform.SetParent(parent, true);
        instance.transform.position = position;
        return instance;
    }

    private static void EnsurePlaytestSceneOpen()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path == ScenePath)
        {
            return;
        }

        if (scene.isDirty)
        {
            EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        }

        EditorSceneManager.OpenScene(ScenePath);
    }

    private static void FrameObject(GameObject target)
    {
        SceneView sceneView = SceneView.lastActiveSceneView;
        if (sceneView == null)
        {
            return;
        }

        Bounds bounds = new Bounds(target.transform.position, Vector3.one);
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>();
        bool hasBounds = false;
        for (int i = 0; i < renderers.Length; i++)
        {
            if (!hasBounds)
            {
                bounds = renderers[i].bounds;
                hasBounds = true;
            }
            else
            {
                bounds.Encapsulate(renderers[i].bounds);
            }
        }

        if (!hasBounds)
        {
            SuperMap superMap = target.GetComponentInChildren<SuperMap>();
            float width = superMap != null ? superMap.m_Width : 50f;
            float height = superMap != null ? superMap.m_Height : 22f;
            bounds = new Bounds(new Vector3(width * 0.5f, -height * 0.5f, 0f), new Vector3(width, height, 1f));
        }

        sceneView.Frame(bounds, false);
        sceneView.Repaint();
    }

    private void RefreshMaps()
    {
        mapPaths.Clear();
        mapPaths.AddRange(CollectMapPaths());
    }

    private static List<string> CollectMapPaths()
    {
        List<string> paths = new List<string>();
        string[] guids = AssetDatabase.FindAssets("t:GameObject", new[] { MapFolder });
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            if (path.EndsWith(".tmx"))
            {
                paths.Add(path);
            }
        }

        paths.Sort();
        return paths;
    }

    private static void OpenImportedMap(string path)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null)
        {
            EditorUtility.DisplayDialog("Tiled Rooms", "Could not load imported room: " + path, "OK");
            return;
        }

        AssetDatabase.OpenAsset(prefab);
    }
}
