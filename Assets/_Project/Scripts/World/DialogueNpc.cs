using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueNpc : MonoBehaviour
{
    private Transform player;
    private bool talking;
    private bool choosing;
    private int lineIndex;
    private float holdTimer;
    private readonly string[] lines =
    {
        "Dummy NPC: You woke below, Pilgrim.",
        "Dummy NPC: Another soul swore you had a different name.",
        "Dummy NPC: I have a wish. Bring me proof you can climb.",
        "A memory surfaces. It may not be yours."
    };

    private void Awake()
    {
        PlayerMovement movement = FindAnyObjectByType<PlayerMovement>();
        if (movement != null) player = movement.transform;
    }

    private bool NearPlayer()
    {
        return player != null &&
            Vector2.Distance(player.position, transform.position) < 2f;
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (!talking)
        {
            if (NearPlayer() && Time.timeScale > 0f &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                talking = true;
                choosing = false;
                lineIndex = 0;
                Time.timeScale = 0f;
                SaveService.Current.dummyNpcMet = true;
                if (SaveService.Current.dummyQuestState == 0)
                    SaveService.Current.dummyQuestState = 1;
                SaveService.Save();
            }
            return;
        }

        if (choosing) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close();
            return;
        }

        bool advance = Keyboard.current.eKey.wasPressedThisFrame;
        if (Keyboard.current.eKey.isPressed)
        {
            holdTimer += Time.unscaledDeltaTime;
            if (holdTimer > 0.35f)
            {
                advance = true;
                holdTimer = 0.2f;
            }
        }
        else holdTimer = 0f;

        if (advance)
        {
            lineIndex++;
            if (lineIndex >= lines.Length) choosing = true;
        }
    }

    private void Close()
    {
        talking = false;
        choosing = false;
        Time.timeScale = 1f;
    }

    private void ChooseMemory(bool accepted, bool rejected)
    {
        GameSaveData save = SaveService.Current;
        save.memory1Accepted = accepted;
        save.memory1Rejected = rejected;
        save.dummyQuestState = 2;
        SaveService.Save();
        Close();
    }

    private void OnGUI()
    {
        if (!talking)
        {
            if (NearPlayer() && Time.timeScale > 0f)
            {
                GUI.Label(new Rect(Screen.width * 0.5f - 100f,
                    Screen.height * 0.68f, 200f, 36f), "E — Talk");
            }
            return;
        }

        float w = Mathf.Min(900f, Screen.width * 0.85f);
        float x = (Screen.width - w) * 0.5f;
        float y = Screen.height * 0.72f;
        GUI.Box(new Rect(x, y, w, 150f), GUIContent.none);

        if (!choosing)
        {
            GUI.Label(new Rect(x + 24f, y + 24f, w - 48f, 70f),
                lines[lineIndex]);
            GUI.Label(new Rect(x + 24f, y + 108f, w - 48f, 30f),
                "E advance (hold = fast)   Esc close");
        }
        else
        {
            GUI.Label(new Rect(x + 24f, y + 18f, w - 48f, 36f),
                "Memory 1 — what do you do?");
            float bw = (w - 72f) / 3f;
            if (GUI.Button(new Rect(x + 24f, y + 70f, bw, 48f),
                "Accept memory")) ChooseMemory(true, false);
            if (GUI.Button(new Rect(x + 48f + bw, y + 70f, bw, 48f),
                "Reject memory")) ChooseMemory(false, true);
            if (GUI.Button(new Rect(x + 72f + bw * 2f, y + 70f, bw, 48f),
                "Not yet")) Close();
        }
    }
}