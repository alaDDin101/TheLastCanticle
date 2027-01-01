using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private string checkpointId = "testRoom_checkpoint";

    private PlayerSaveSync playerSync;
    private string feedback = string.Empty;
    private float feedbackTimer;
    private void Awake()
    {
        GetComponent<Collider2D>().enabled = false;
    }
    private void Update()
    {
        if (feedbackTimer > 0f) feedbackTimer -= Time.deltaTime;

        playerSync = null;
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            transform.position,
            new Vector2(1.2f, 1.8f),
            0f);
        foreach (Collider2D hit in hits)
        {
            PlayerSaveSync sync = hit.GetComponentInParent<PlayerSaveSync>();
            if (sync != null)
            {
                playerSync = sync;
                break;
            }
        }

        bool interactPressed =
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame;

        if (playerSync != null && interactPressed)
        {
            Vector3 respawn = transform.position
                + Vector3.left * 0.8f
                + Vector3.up * 0.08f;
            playerSync.RestAtCheckpoint(checkpointId, respawn); feedback = "Rested — game saved";
            feedbackTimer = 2f;
        }
    }

    private void OnGUI()
    {
        string text = feedbackTimer > 0f
            ? feedback
            : playerSync != null ? "Press E to rest" : string.Empty;
        if (string.IsNullOrEmpty(text)) return;

        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 22,
            fontStyle = FontStyle.Bold
        };
        style.normal.textColor = Color.white;
        GUI.Label(new Rect(0f, Screen.height * 0.18f, Screen.width, 40f),
            text, style);
    }
}