using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerMovement))]
public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 5;

    [Header("Invincibility")]
    [SerializeField] private float invincibilityDuration = 1f;
    [SerializeField] private float blinkInterval = 0.08f;
    [SerializeField] [Range(0f, 1f)] private float blinkAlpha = 0.25f;

    [Header("Death / Respawn")]
    [SerializeField] private float respawnDelay = 0.6f;
    [SerializeField] private float respawnGraceDuration = 1.5f;
    [SerializeField] private float knockbackSpeed = 4f;
    [SerializeField] private float knockbackUpSpeed = 2f;
    [SerializeField] private float knockbackDuration = 0.15f;

    [Header("Debug")]
    [Tooltip("Placeholder damage source for testing: press H to take one hit.")]
    [SerializeField] private bool debugHitKey = true;

    private Rigidbody2D rb;
    private PlayerMovement movement;
    private PlayerAttack attack;
    private SpriteRenderer[] renderers;
    private Color[] baseColors;
    private Vector3 respawnPosition;
    private float invincibilityTimer;
    private bool isDead;

    public int MaxHealth => maxHealth;
    public int CurrentHealth { get; private set; }
    public bool IsInvincible => invincibilityTimer > 0f;
    public bool IsDead => isDead;
    public int HitsTaken { get; private set; }
    public int DeathCount { get; private set; }
    public int RespawnCount { get; private set; }

    public event System.Action<int, int> HealthChanged;
    /// <summary>Raised once for every hit that lands (including the lethal one), before Died.</summary>
    public event System.Action Damaged;
    public event System.Action Died;
    public event System.Action Respawned;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();
        attack = GetComponent<PlayerAttack>();
        CurrentHealth = maxHealth;

        // The room start is wherever the player is placed in the scene.
        respawnPosition = transform.position;

        CacheRenderers();
    }

    private void Update()
    {
        if (debugHitKey
            && Keyboard.current != null
            && Keyboard.current.hKey.wasPressedThisFrame)
        {
            TakeDamage(1);
        }

        if (invincibilityTimer > 0f)
        {
            invincibilityTimer -= Time.deltaTime;
            if (invincibilityTimer <= 0f)
            {
                invincibilityTimer = 0f;
                SetBlinkVisible(true);
            }
            else
            {
                // Alternate dim/normal on a fixed interval.
                bool dim = Mathf.FloorToInt(invincibilityTimer / blinkInterval) % 2 == 0;
                SetBlinkVisible(!dim);
            }
        }
    }

    public bool TakeDamage(int amount)
    {
        return TakeDamage(amount, null);
    }

    public bool TakeDamage(int amount, Vector2? sourcePosition)
    {
        if (amount <= 0 || isDead || IsInvincible)
        {
            return false;
        }

        HitsTaken++;
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        HealthChanged?.Invoke(CurrentHealth, maxHealth);
        Damaged?.Invoke();

        if (CurrentHealth <= 0)
        {
            StartCoroutine(DieAndRespawn());
        }
        else
        {
            invincibilityTimer = invincibilityDuration;

            int knockbackDirection = sourcePosition.HasValue
                ? (transform.position.x >= sourcePosition.Value.x ? 1 : -1)
                : -movement.Facing;
            movement.ApplyDamageKnockback(
                knockbackDirection,
                knockbackSpeed,
                knockbackUpSpeed,
                knockbackDuration
            );
        }

        return true;
    }

    /// <summary>
    /// Restores up to <paramref name="amount"/> health, never above max.
    /// Returns true if any health was actually restored.
    /// </summary>
    public bool Heal(int amount)
    {
        if (amount <= 0 || isDead || CurrentHealth >= maxHealth)
        {
            return false;
        }

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        HealthChanged?.Invoke(CurrentHealth, maxHealth);
        return true;
    }

    public void SetRespawnPoint(Vector3 position)
    {
        respawnPosition = position;
    }

    private IEnumerator DieAndRespawn()
    {
        isDead = true;
        DeathCount++;
        invincibilityTimer = 0f;

        // Placeholder death: freeze, hide and cut control. No animation yet.
        movement.enabled = false;
        if (attack != null)
        {
            attack.enabled = false;
        }

        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        SetRenderersEnabled(false);
        Died?.Invoke();

        yield return new WaitForSeconds(respawnDelay);

        Respawn();
    }

    private void Respawn()
    {
        transform.position = respawnPosition;
        rb.position = respawnPosition;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = true;

        CurrentHealth = maxHealth;
        invincibilityTimer = respawnGraceDuration;
        isDead = false;
        RespawnCount++;

        SetRenderersEnabled(true);
        SetBlinkVisible(true);

        movement.ResetForRespawn();
        movement.enabled = true;
        if (attack != null)
        {
            attack.ResetForRespawn();
            attack.enabled = true;
        }

        HealthChanged?.Invoke(CurrentHealth, maxHealth);
        Respawned?.Invoke();
    }

    private void CacheRenderers()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>(true);
        baseColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            baseColors[i] = renderers[i].color;
        }
    }

    private void SetRenderersEnabled(bool visible)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].enabled = visible;
        }
    }

    private void SetBlinkVisible(bool normal)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            Color color = baseColors[i];
            color.a = normal ? baseColors[i].a : baseColors[i].a * blinkAlpha;
            renderers[i].color = color;
        }
    }
}
