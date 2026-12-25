using UnityEngine;

/// <summary>
/// Visual and audio feedback for walking, landing, and swinging.
/// Reads movement and attack state; never changes physics, hitboxes, or input.
/// </summary>
public class GreyboxPlayerFeedback : MonoBehaviour
{
    private const float RunDustInterval = 1f / 6f;
    private const float FootstepInterval = 0.34f;
    private const float SquashTime = 0.12f;

    private PlayerMovement movement;
    private PlayerAttack attack;
    private Rigidbody2D body;
    private Transform visual;
    private Vector3 visualRest;
    private SpriteRenderer swingArc;
    private bool wasGrounded = true;
    private float dustCooldown;
    private float stepCooldown;
    private float squashTimer;
    private int lastSwing;

    public static void Attach(GameObject player)
    {
        if (player != null && player.GetComponent<GreyboxPlayerFeedback>() == null)
        {
            player.AddComponent<GreyboxPlayerFeedback>();
        }
    }

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        attack = GetComponent<PlayerAttack>();
        body = GetComponent<Rigidbody2D>();
        visual = transform.Find("Visual");
        if (visual != null)
        {
            visualRest = visual.localScale;
        }

        swingArc = GreyboxDressing.Shape(
            transform,
            "SwingArc",
            transform.position,
            new Vector2(0.85f, 0.18f),
            new Color(GreyboxDressing.GlyphColor.r, GreyboxDressing.GlyphColor.g, GreyboxDressing.GlyphColor.b, 0.45f),
            7
        );
        swingArc.enabled = false;
    }

    private void Update()
    {
        if (movement == null || body == null)
        {
            return;
        }

        bool grounded = movement.IsGrounded();
        bool moving = grounded && Mathf.Abs(body.linearVelocity.x) > 0.4f;

        dustCooldown -= Time.deltaTime;
        stepCooldown -= Time.deltaTime;

        if (moving && dustCooldown <= 0f)
        {
            SpawnDust(0.16f);
            dustCooldown = RunDustInterval;
        }

        if (moving && stepCooldown <= 0f)
        {
            PlaceholderAudio.Play(PlaceholderAudio.Footstep, 0.11f);
            stepCooldown = FootstepInterval;
        }

        if (grounded && !wasGrounded && body.linearVelocity.y <= 0.2f)
        {
            SpawnDust(0.28f);
            squashTimer = SquashTime;
        }

        wasGrounded = grounded;
        UpdateSquash();
        UpdateSwing();
    }

    private void UpdateSquash()
    {
        if (visual == null)
        {
            return;
        }

        if (squashTimer > 0f)
        {
            squashTimer -= Time.deltaTime;
            float u = 1f - Mathf.Clamp01(squashTimer / SquashTime);
            float dip = Mathf.Sin(u * Mathf.PI);
            visual.localScale = new Vector3(
                visualRest.x * (1f + 0.08f * dip),
                visualRest.y * (1f - 0.16f * dip),
                visualRest.z
            );
            if (squashTimer <= 0f)
            {
                visual.localScale = visualRest;
            }
        }
    }

    private void UpdateSwing()
    {
        if (attack == null || swingArc == null)
        {
            return;
        }

        if (attack.SwingCount != lastSwing)
        {
            lastSwing = attack.SwingCount;
            PlaceholderAudio.Play(PlaceholderAudio.Swing, 0.1f);
        }

        bool show = attack.IsAttacking;
        swingArc.enabled = show;
        if (!show)
        {
            return;
        }

        int facing = movement.Facing;
        swingArc.transform.position = transform.position + new Vector3(0.72f * facing, 0.05f, 0f);
        swingArc.transform.rotation = Quaternion.Euler(0f, 0f, facing > 0 ? -28f : 28f);
    }

    private void SpawnDust(float size)
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject puff = new GameObject("RunDust");
            puff.transform.position = transform.position + new Vector3((i - 1) * 0.12f, -0.52f, 0f);
            puff.transform.localScale = Vector3.one * size;
            SpriteRenderer renderer = puff.AddComponent<SpriteRenderer>();
            renderer.sprite = GreyboxDressing.SharedSprite;
            renderer.color = new Color(0.62f, 0.60f, 0.55f, 0.55f);
            renderer.sortingOrder = 4;
            GreyboxDressing.UseExactColor(renderer);
            puff.AddComponent<GreyboxDustFade>().Configure(0.22f);
        }
    }
}

public class GreyboxDustFade : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private float life;
    private float duration;
    private Vector3 velocity;

    public void Configure(float seconds)
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        duration = seconds;
        life = seconds;
        velocity = new Vector3(Random.Range(-0.4f, 0.4f), Random.Range(0.3f, 0.7f), 0f);
    }

    private void Update()
    {
        life -= Time.deltaTime;
        transform.position += velocity * Time.deltaTime;
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = 0.55f * Mathf.Clamp01(life / duration);
            spriteRenderer.color = color;
        }

        if (life <= 0f)
        {
            Destroy(gameObject);
        }
    }
}
