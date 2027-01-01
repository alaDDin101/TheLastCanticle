using UnityEngine;
using UnityEngine.InputSystem;

public class MapJournalScreen : MonoBehaviour
{
    private enum MapScreen { Closed, Map, Inventory }
    private MapScreen screen = MapScreen.Closed;
    private Transform player;
    private Transform checkpoint;
    private readonly string[] zoneNames =
        { "Start", "Checkpoint", "Spikes", "Platforms" };
    private bool[] visited = new bool[4];

    private void Awake()
    {
        PlayerMovement movement = FindAnyObjectByType<PlayerMovement>();
        if (movement != null) player = movement.transform;
        Checkpoint cp = FindAnyObjectByType<Checkpoint>();
        if (cp != null) checkpoint = cp.transform;
        LoadVisited();
    }

    private void Update()
    {
        if (Keyboard.current == null) return;
        if (screen == MapScreen.Closed && Time.timeScale <= 0f) return;

        if (Keyboard.current.mKey.wasPressedThisFrame)
            Toggle(MapScreen.Map);
        else if (Keyboard.current.iKey.wasPressedThisFrame)
            Toggle(MapScreen.Inventory);
        else if (screen != MapScreen.Closed &&
                 Keyboard.current.escapeKey.wasPressedThisFrame)
            Toggle(screen);

        if (screen == MapScreen.Closed) MarkVisited();
    }

    private void Toggle(MapScreen target)
    {
        screen = screen == target ? MapScreen.Closed : target;
        Time.timeScale = screen == MapScreen.Closed ? 1f : 0f;
        if (screen == MapScreen.Closed) SaveVisited();
    }

    private int CurrentZone()
    {
        if (player == null) return 0;
        if (player.position.y > -2f || player.position.x > 6f) return 3;
        if (player.position.x > -4f) return 2;
        if (player.position.x > -12f) return 1;
        return 0;
    }

    private void MarkVisited()
    {
        int zone = CurrentZone();
        if (!visited[zone])
        {
            visited[zone] = true;
            SaveVisited();
        }
    }

    private void LoadVisited()
    {
        string raw = SaveService.Current.visitedZones;
        if (string.IsNullOrEmpty(raw)) return;
        string[] parts = raw.Split(',');
        for (int i = 0; i < visited.Length && i < parts.Length; i++)
            visited[i] = parts[i] == "1";
    }

    private void SaveVisited()
    {
        string[] parts = new string[visited.Length];
        for (int i = 0; i < visited.Length; i++)
            parts[i] = visited[i] ? "1" : "0";
        SaveService.Current.visitedZones = string.Join(",", parts);
        SaveService.Save();
    }

    private void OnGUI()
    {
        if (screen == MapScreen.Closed) return;
        GUI.Box(new Rect(0, 0, Screen.width, Screen.height), GUIContent.none);
        if (screen == MapScreen.Map) DrawMap();
        else DrawInventory();
    }

    private void DrawMap()
    {
        float w = Mathf.Min(900f, Screen.width * 0.85f);
        float h = 220f;
        float x = (Screen.width - w) * 0.5f;
        float y = Screen.height * 0.32f;
        GUI.Label(new Rect(x, y - 60f, w, 40f),
            "Map — M/Esc close, click map to place/remove pin");
        float zoneW = w / zoneNames.Length;
        for (int i = 0; i < zoneNames.Length; i++)
        {
            Rect rect = new Rect(x + i * zoneW + 6f, y, zoneW - 12f, h);
            GUI.Box(rect, visited[i] ? zoneNames[i] : "???");
            if (i == CurrentZone())
                GUI.Label(new Rect(rect.x + 10f, rect.y + h - 40f, 120f, 30f),
                    "● You");
            if (i == 1 && visited[i])
                GUI.Label(new Rect(rect.x + 10f, rect.y + 40f, 160f, 30f),
                    "◆ Checkpoint");
        }

        GameSaveData save = SaveService.Current;
        if (save.hasPin)
        {
            GUI.Label(new Rect(x + save.pinX * w - 10f,
                y + save.pinY * h - 10f, 30f, 30f), "📍");
        }

        Event e = Event.current;
        if (e.type == EventType.MouseDown &&
            new Rect(x, y, w, h).Contains(e.mousePosition))
        {
            float px = (e.mousePosition.x - x) / w;
            float py = (e.mousePosition.y - y) / h;
            if (save.hasPin &&
                Mathf.Abs(save.pinX - px) < 0.04f &&
                Mathf.Abs(save.pinY - py) < 0.08f)
            {
                save.hasPin = false;
            }
            else
            {
                save.hasPin = true;
                save.pinX = px;
                save.pinY = py;
            }
            SaveService.Save();
        }
    }

    private void DrawInventory()
    {
        float w = 560f;
        float x = (Screen.width - w) * 0.5f;
        float y = Screen.height * 0.2f;
        GameSaveData save = SaveService.Current;
        bool nearCheckpoint = player != null && checkpoint != null &&
            Vector2.Distance(player.position, checkpoint.position) < 2.5f;

        GUI.Label(new Rect(x, y, w, 40f), "Inventory — I/Esc close");
        y += 60f;
        GUI.Label(new Rect(x, y, w, 40f),
            $"Talisman slots: {save.talismanSlots} / 4");
        y += 50f;
        GUI.Label(new Rect(x, y, w, 40f),
            save.dummyTalismanEquipped
                ? "Dummy Talisman: EQUIPPED (downside placeholder)"
                : "Dummy Talisman: not equipped");
        y += 50f;
        GUI.enabled = nearCheckpoint && save.dummyTalismanOwned;
        if (GUI.Button(new Rect(x, y, w, 48f),
            !save.dummyTalismanOwned
                ? "Dummy Talisman not owned — buy at shop"
                : nearCheckpoint
                    ? (save.dummyTalismanEquipped ? "Unequip" : "Equip")
                    : "Equip locked — rest point only"))
        {
            save.dummyTalismanEquipped = !save.dummyTalismanEquipped;
            SaveService.Save();
        }
        GUI.enabled = true;
        y += 90f;
        string memory = save.memory1Accepted ? "accepted" :
            save.memory1Rejected ? "rejected" : "undecided";
        string quest = save.dummyQuestState == 2 ? "complete" :
        save.dummyQuestState == 1 ? "active" : "not started";
            GUI.Label(new Rect(x, y, w, 120f),
                $"Journal\nMemory 1: {memory}\nDummy NPC wish: {quest}\n{Loc.Get("arabic_test")}\nNo quest markers — explore and remember.");
    }
}