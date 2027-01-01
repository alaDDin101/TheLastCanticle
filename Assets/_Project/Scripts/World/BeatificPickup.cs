using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class BeatificPickup : MonoBehaviour
{
    private string promptText = string.Empty;
    private float promptTimer;
    private GUIStyle promptStyle;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerMovement movement = other.GetComponentInParent<PlayerMovement>();
        if (movement == null || movement.BeatificUnlocked)
        {
            return;
        }

        movement.BeatificUnlocked = true;
        promptText = "Beatific Step — press Jump again in the air";
        promptTimer = 3f;
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;
    }

    private void Update()
    {
        if (promptTimer > 0f)
        {
            promptTimer -= Time.deltaTime;
        }
    }

    private void OnGUI()
    {
        if (promptTimer <= 0f)
        {
            return;
        }

        if (promptStyle == null)
        {
            promptStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 22,
                fontStyle = FontStyle.Bold
            };
            promptStyle.normal.textColor = Color.white;
        }

        GUI.Label(
            new Rect(0f, Screen.height * 0.18f, Screen.width, 40f),
            promptText,
            promptStyle
        );
    }
}