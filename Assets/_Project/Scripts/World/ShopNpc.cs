using UnityEngine;
using UnityEngine.InputSystem;

public class ShopNpc : MonoBehaviour
{
    private Transform player;
    private bool open;
    private string message = "";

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
        if (!open && NearPlayer() && Time.timeScale > 0f &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            open = true;
            message = "";
            Time.timeScale = 0f;
        }
        else if (open && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            open = false;
            Time.timeScale = 1f;
        }
    }

    private void BuyTalisman()
    {
        GameSaveData save = SaveService.Current;
        if (save.dummyTalismanOwned || save.currency < 50) return;
        save.currency -= 50;
        save.dummyTalismanOwned = true;
        SaveService.Save();
        message = "Bought Dummy Talisman. Equip it at checkpoint (I).";
    }

    private void BuyHealth()
    {
        GameSaveData save = SaveService.Current;
        if (save.healthUpgradeOwned || save.currency < 100) return;
        save.currency -= 100;
        save.healthUpgradeOwned = true;
        SaveService.Save();
        message = "Bought Health Upgrade flag (dummy).";
    }

    private void OnGUI()
    {
        if (!open)
        {
            if (NearPlayer() && Time.timeScale > 0f)
                GUI.Label(new Rect(Screen.width * 0.5f - 100f,
                    Screen.height * 0.68f, 200f, 36f), "E — Shop");
            return;
        }

        GameSaveData save = SaveService.Current;
        float w = 560f;
        float x = (Screen.width - w) * 0.5f;
        float y = Screen.height * 0.25f;
        GUI.Box(new Rect(x, y, w, 330f), GUIContent.none);
        GUI.Label(new Rect(x + 24f, y + 20f, w - 48f, 40f),
            $"Shop (dummy prices)   Currency: {save.currency}");
        GUI.enabled = !save.dummyTalismanOwned && save.currency >= 50;
        if (GUI.Button(new Rect(x + 24f, y + 80f, w - 48f, 52f),
            save.dummyTalismanOwned
                ? "Dummy Talisman — owned"
                : "Buy Dummy Talisman — 50")) BuyTalisman();
        GUI.enabled = !save.healthUpgradeOwned && save.currency >= 100;
        if (GUI.Button(new Rect(x + 24f, y + 150f, w - 48f, 52f),
            save.healthUpgradeOwned
                ? "Health Upgrade — owned"
                : "Buy Health Upgrade — 100")) BuyHealth();
        GUI.enabled = true;
        GUI.Label(new Rect(x + 24f, y + 225f, w - 48f, 60f),
            message + "\nEsc close");
    }
}