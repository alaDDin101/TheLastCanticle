using UnityEngine;

public class GlyphSlab : MonoBehaviour
{
    private const float StandTime = 0.4f;
    private const float FallSpeed = 12f;
    private const float StunDuration = 1.5f;
    private const float MaxLife = 3f;

    private BoxCollider2D box;
    private float timer;
    private bool falling;
    private bool hasStunned;

    public static void Spawn(Vector2 position)
    {
        GameObject slab = new GameObject("GlyphSlab");
        slab.transform.position = position;
        slab.AddComponent<GlyphSlab>();
    }

    private void Awake()
    {
        transform.localScale = new Vector3(1.1f, 0.18f, 1f);

        SpriteRenderer renderer = gameObject.AddComponent<SpriteRenderer>();
        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        renderer.sprite = Sprite.Create(
            texture, new Rect(0f, 0f, 1f, 1f),
            new Vector2(0.5f, 0.5f), 1f);
        renderer.color = new Color(1f, 0.85f, 0.35f, 0.95f);
        renderer.sortingOrder = 5;

        box = gameObject.AddComponent<BoxCollider2D>();
        box.size = Vector2.one;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (!falling && timer >= StandTime)
        {
            falling = true;
            box.isTrigger = true;
        }

        if (falling)
        {
            transform.position += Vector3.down * FallSpeed * Time.deltaTime;
        }

        if (timer >= MaxLife)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!falling)
        {
            return;
        }

        FirstEnemy enemy = other.GetComponentInParent<FirstEnemy>();
        if (enemy != null && !hasStunned)
        {
            hasStunned = true;
            enemy.ApplyStun(StunDuration);
            Destroy(gameObject);
            return;
        }

        if (other.GetComponentInParent<PlayerMovement>() == null &&
            other.GetComponentInParent<FirstEnemy>() == null)
        {
            Destroy(gameObject);
        }
    }
}