using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerMovement))]
public class PlayerMockFeedback : MonoBehaviour
{
    [Header("Run / Idle")]
    [SerializeField] private float runLeanDegrees = 6f;
    [SerializeField] private float runBobHeight = 0.05f;
    [SerializeField] private float runBobSpeed = 11f;
    [SerializeField] private float idleBreatheAmount = 0.015f;
    [SerializeField] private float idleBreatheSpeed = 2.2f;

    [Header("Jump / Fall / Land")]
    [SerializeField] private float jumpStretch = 0.12f;
    [SerializeField] private float fallStretch = 0.08f;
    [SerializeField] private float landSquash = 0.18f;
    [SerializeField] private float landDuration = 0.16f;
    [SerializeField] private float minLandImpactSpeed = 2f;

    [Header("Hurt")]
    [SerializeField] private float hurtPulse = 0.1f;
    [SerializeField] private float hurtDuration = 0.18f;

    [Header("Dust")]
    [SerializeField] private int landDustCount = 7;
    [SerializeField] private float runDustInterval = 0.18f;

    private class Dust
    {
        public Transform Transform;
        public SpriteRenderer Renderer;
        public Vector2 Velocity;
        public float Life;
        public float MaxLife;
    }

    private Rigidbody2D rb;
    private PlayerMovement movement;
    private PlayerHealth health;
    private Transform visual;
    private SpriteRenderer visualRenderer;
    private Vector3 basePosition;
    private Vector3 baseScale;
    private Quaternion baseRotation;
    private bool wasGrounded = true;
    private float previousVelocityY;
    private float airborneTime;
    private float landTimer;
    private float landStrength;
    private float hurtTimer;
    private float runDustTimer;
    private float time;
    private Sprite dustSprite;
    private readonly List<Dust> dust = new List<Dust>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();
        health = GetComponent<PlayerHealth>();
        visual = transform.Find("Visual");
        if (visual == null)
        {
            Debug.LogWarning("PlayerMockFeedback: no Visual child found.", this);
            enabled = false;
            return;
        }
        visualRenderer = visual.GetComponent<SpriteRenderer>();
        basePosition = visual.localPosition;
        baseScale = visual.localScale;
        baseRotation = visual.localRotation;
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.Damaged += OnDamaged;
            health.Respawned += OnRespawned;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.Damaged -= OnDamaged;
            health.Respawned -= OnRespawned;
        }
        RestoreVisual();
        ClearDust();
    }

    private void OnDamaged() { hurtTimer = hurtDuration; }

    private void OnRespawned()
    {
        landTimer = 0f;
        hurtTimer = 0f;
        airborneTime = 0f;
        wasGrounded = true;
        previousVelocityY = 0f;
        RestoreVisual();
        ClearDust();
    }

    private void LateUpdate()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        time += dt;
        UpdateDust(dt);
        if (health != null && health.IsDead)
        {
            RestoreVisual();
            return;
        }
        bool grounded = movement.IsGrounded() && !movement.IsOnLedge;
        Vector2 velocity = rb.linearVelocity;
        if (!grounded && !movement.IsOnLedge) airborneTime += dt;
        if (grounded && !wasGrounded && airborneTime > 0.08f && previousVelocityY < -minLandImpactSpeed)
        {
            landStrength = Mathf.Clamp01((-previousVelocityY - minLandImpactSpeed) / 10f);
            landTimer = landDuration;
            SpawnDust(landDustCount, 1f + landStrength);
        }
        if (grounded) airborneTime = 0f;
        wasGrounded = grounded;
        previousVelocityY = velocity.y;
        landTimer = Mathf.Max(0f, landTimer - dt);
        hurtTimer = Mathf.Max(0f, hurtTimer - dt);
        float scaleX = 1f;
        float scaleY = 1f;
        float offsetY = 0f;
        float lean = 0f;
        if (movement.IsOnLedge)
        {
            lean = Mathf.Sin(time * 1.6f) * 1f;
        }
        else if (!grounded)
        {
            float stretch = velocity.y > 0f
                ? jumpStretch * Mathf.Clamp01(velocity.y / 10f)
                : fallStretch * Mathf.Clamp01(-velocity.y / 14f);
            scaleY += stretch;
            scaleX -= stretch * 0.55f;
            lean = -movement.Facing * 2f;
        }
        else if (Mathf.Abs(velocity.x) > 0.5f)
        {
            float speed01 = Mathf.Clamp01(Mathf.Abs(velocity.x) / 5.5f);
            lean = -Mathf.Sign(velocity.x) * runLeanDegrees * speed01;
            offsetY = Mathf.Abs(Mathf.Sin(time * runBobSpeed)) * runBobHeight * speed01;
            runDustTimer -= dt;
            if (runDustTimer <= 0f)
            {
                runDustTimer = runDustInterval;
                SpawnDust(1, 0.45f);
            }
        }
        else
        {
            float breathe = Mathf.Sin(time * idleBreatheSpeed) * idleBreatheAmount;
            scaleY += breathe;
            scaleX -= breathe * 0.5f;
        }
        if (landTimer > 0f)
        {
            float land01 = landTimer / landDuration;
            float squash = landSquash * (0.45f + 0.55f * landStrength) * land01;
            scaleY -= squash;
            scaleX += squash * 0.8f;
        }
        if (hurtTimer > 0f)
        {
            float hurt01 = hurtTimer / hurtDuration;
            scaleX += hurtPulse * hurt01;
            scaleY -= hurtPulse * 0.6f * hurt01;
        }
        offsetY += (scaleY - 1f) * baseScale.y * 0.5f;
        float blend = 1f - Mathf.Exp(-dt * 18f);
        visual.localScale = Vector3.Lerp(visual.localScale,
            new Vector3(baseScale.x * scaleX, baseScale.y * scaleY, baseScale.z), blend);
        visual.localPosition = Vector3.Lerp(visual.localPosition,
            basePosition + new Vector3(0f, offsetY, 0f), blend);
        visual.localRotation = Quaternion.Slerp(visual.localRotation,
            baseRotation * Quaternion.Euler(0f, 0f, lean), blend);
    }

    private void SpawnDust(int count, float strength)
    {
        if (dustSprite == null) dustSprite = CreateWhiteSprite();
        Vector3 feet = transform.position + new Vector3(0f, -0.52f, 0f);
        for (int i = 0; i < count; i++)
        {
            GameObject puff = new GameObject("MockDust");
            puff.transform.position = feet + new Vector3(
                Random.Range(-0.28f, 0.28f), Random.Range(0f, 0.06f), 0f);
            float size = Random.Range(0.07f, 0.14f) * strength;
            puff.transform.localScale = new Vector3(size, size * 0.7f, 1f);
            SpriteRenderer renderer = puff.AddComponent<SpriteRenderer>();
            renderer.sprite = dustSprite;
            renderer.color = new Color(0.72f, 0.68f, 0.62f, 0.45f);
            if (visualRenderer != null)
                renderer.sortingOrder = visualRenderer.sortingOrder - 1;
            float life = Random.Range(0.28f, 0.45f);
            dust.Add(new Dust
            {
                Transform = puff.transform,
                Renderer = renderer,
                Velocity = new Vector2(
                    Random.Range(-1.1f, 1.1f) * strength,
                    Random.Range(0.25f, 0.8f) * strength),
                Life = life,
                MaxLife = life
            });
        }
    }

    private void UpdateDust(float dt)
    {
        for (int i = dust.Count - 1; i >= 0; i--)
        {
            Dust puff = dust[i];
            puff.Life -= dt;
            if (puff.Life <= 0f || puff.Transform == null)
            {
                if (puff.Transform != null) Destroy(puff.Transform.gameObject);
                dust.RemoveAt(i);
                continue;
            }
            puff.Velocity = new Vector2(
                puff.Velocity.x * (1f - dt * 3f),
                puff.Velocity.y - dt * 1.2f);
            puff.Transform.position += (Vector3)(puff.Velocity * dt);
            Color color = puff.Renderer.color;
            color.a = 0.45f * (puff.Life / puff.MaxLife);
            puff.Renderer.color = color;
        }
    }

    private void ClearDust()
    {
        for (int i = dust.Count - 1; i >= 0; i--)
        {
            if (dust[i].Transform != null) Destroy(dust[i].Transform.gameObject);
        }
        dust.Clear();
    }

    private void RestoreVisual()
    {
        if (visual == null) return;
        visual.localPosition = basePosition;
        visual.localScale = baseScale;
        visual.localRotation = baseRotation;
    }

    private static Sprite CreateWhiteSprite()
    {
        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        texture.filterMode = FilterMode.Point;
        return Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f),
            new Vector2(0.5f, 0.5f), 1f);
    }
}