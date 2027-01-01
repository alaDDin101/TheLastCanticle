using UnityEngine;

public class ScourgePickup : MonoBehaviour
{
    private float promptTimer;
    private bool taken;

    private void Update()
    {
        if (promptTimer > 0f) promptTimer -= Time.unscaledDeltaTime;
        if (taken) return;

        Collider2D[] hits = Physics2D.OverlapBoxAll(
            transform.position, new Vector2(1.2f, 1.2f), 0f);
        foreach (Collider2D hit in hits)
        {
            PlayerAttack attack = hit.GetComponent<PlayerAttack>();
            if (attack == null)
                attack = hit.GetComponentInParent<PlayerAttack>();
            if (attack == null || attack.ScourgeOwned) continue;

            attack.ScourgeOwned = true;
            SaveService.Current.scourgeOwned = true;
            SaveService.Save();
            promptTimer = 3f;
            taken = true;
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null) sr.enabled = false;
            break;
        }
    }

    private void OnGUI()
    {
        if (promptTimer <= 0f) return;
        GUI.Label(new Rect(Screen.width * 0.5f - 260f,
            Screen.height * 0.72f, 520f, 40f),
            "Scourge — Attack J, Down+Attack in air to pogo, Up+Attack arc");
    }
}