using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Placeholder resource + heal loop: landing a swing earns Resource, pressing Heal
/// spends Resource to restore health over a short channel. The channel locks movement
/// and attacking, and is cancelled (without refund) if the player is hurt.
///
/// Deliberately generic: names, numbers and feel are placeholders to be replaced by
/// the real ability design (2.0). All values are tunable in the Inspector.
/// </summary>
[RequireComponent(typeof(PlayerHealth))]
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerAttack))]
public class PlayerHeal : MonoBehaviour
{
    [Header("Resource")]
    [SerializeField] private int maxResource = 100;
    [Tooltip("Gained once per swing that lands a hit. Whiffs gain nothing.")]
    [SerializeField] private int resourcePerHit = 20;

    [Header("Heal")]
    [SerializeField] private int healCost = 50;
    [SerializeField] private int healAmount = 1;
    [SerializeField] private float channelDuration = 1f;

    [Header("Feedback (placeholder text, replaced by the HUD later)")]
    [SerializeField] private float feedbackDuration = 1.2f;

    private PlayerHealth health;
    private PlayerMovement movement;
    private PlayerAttack attack;
    private PlayerInput playerInput;
    private InputAction healAction;
    private bool healPressed;
    private float channelTimer;
    private string feedbackText = string.Empty;
    private float feedbackTimer;
    private GUIStyle feedbackStyle;
    private Camera feedbackCamera;

    public int MaxResource => maxResource;
    public int Resource { get; private set; }
    public int HealCost => healCost;
    public bool IsChanneling { get; private set; }
    public int HealsCompleted { get; private set; }
    public int HealsCancelled { get; private set; }
    public string LastFeedback => feedbackText;

    public event System.Action<int, int> ResourceChanged;

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();
        movement = GetComponent<PlayerMovement>();
        attack = GetComponent<PlayerAttack>();
        playerInput = GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        attack.SwingHit += OnSwingHit;
        health.Damaged += OnDamaged;
        health.Died += OnDied;
        health.Respawned += OnRespawned;
        CacheHealAction();
    }

    private void OnDisable()
    {
        attack.SwingHit -= OnSwingHit;
        health.Damaged -= OnDamaged;
        health.Died -= OnDied;
        health.Respawned -= OnRespawned;
        CancelChannel(false);
    }

    public void OnHeal(InputValue value)
    {
        if (value.isPressed)
        {
            healPressed = true;
        }
    }

    private void Update()
    {
        CacheHealAction();
        if (healAction != null && healAction.WasPressedThisFrame())
        {
            healPressed = true;
        }

        if (feedbackTimer > 0f)
        {
            feedbackTimer -= Time.deltaTime;
        }

        if (healPressed)
        {
            healPressed = false;
            TryStartHeal();
        }

        if (IsChanneling)
        {
            channelTimer -= Time.deltaTime;
            if (channelTimer <= 0f)
            {
                CompleteHeal();
            }
        }
    }

    private void OnSwingHit()
    {
        if (health.IsDead)
        {
            return;
        }

        SetResource(Resource + resourcePerHit);
    }

    private void TryStartHeal()
    {
        // A press during an active channel is ignored: no restart, no queued second heal.
        if (IsChanneling || health.IsDead)
        {
            return;
        }

        // Never waste resource on a heal that cannot do anything.
        if (health.CurrentHealth >= health.MaxHealth)
        {
            ShowFeedback("Health full");
            return;
        }

        if (Resource < healCost)
        {
            ShowFeedback("Not enough resource");
            return;
        }

        // Cost is paid up front, so an interrupted heal is not refunded.
        SetResource(Resource - healCost);
        IsChanneling = true;
        channelTimer = channelDuration;
        movement.InputLocked = true;
        attack.InputLocked = true;
        ShowFeedback("Healing...", channelDuration);
    }

    private void CompleteHeal()
    {
        IsChanneling = false;
        movement.InputLocked = false;
        attack.InputLocked = false;
        HealsCompleted++;
        health.Heal(healAmount);
        ShowFeedback("Healed");
    }

    private void CancelChannel(bool showMessage)
    {
        if (!IsChanneling)
        {
            return;
        }

        IsChanneling = false;
        channelTimer = 0f;
        movement.InputLocked = false;
        attack.InputLocked = false;
        HealsCancelled++;

        if (showMessage)
        {
            ShowFeedback("Heal interrupted");
        }
    }

    private void OnDamaged()
    {
        CancelChannel(true);
    }

    private void OnDied()
    {
        CancelChannel(false);
        SetResource(0);
    }

    private void OnRespawned()
    {
        CancelChannel(false);
        SetResource(0);
    }

    private void SetResource(int value)
    {
        int clamped = Mathf.Clamp(value, 0, maxResource);
        if (clamped == Resource)
        {
            return;
        }

        Resource = clamped;
        ResourceChanged?.Invoke(Resource, maxResource);
    }

    private void ShowFeedback(string text, float duration = -1f)
    {
        feedbackText = text;
        feedbackTimer = duration > 0f ? duration : feedbackDuration;
    }

    private void CacheHealAction()
    {
        if (healAction != null)
        {
            return;
        }

        if (playerInput == null)
        {
            playerInput = GetComponent<PlayerInput>();
        }

        if (playerInput != null && playerInput.actions != null)
        {
            healAction = playerInput.actions.FindAction("Heal");
        }
    }

    private void OnGUI()
    {
        if (feedbackTimer <= 0f || string.IsNullOrEmpty(feedbackText) || health.IsDead)
        {
            return;
        }

        if (feedbackCamera == null)
        {
            // The Test Room camera is not tagged MainCamera, so fall back to any camera.
            feedbackCamera = Camera.main != null ? Camera.main : FindAnyObjectByType<Camera>();
        }

        Camera cam = feedbackCamera;
        if (cam == null)
        {
            return;
        }

        if (feedbackStyle == null)
        {
            feedbackStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 18,
                fontStyle = FontStyle.Bold
            };
        }

        Vector3 screen = cam.WorldToScreenPoint(transform.position + Vector3.up * 1.4f);
        Rect rect = new Rect(screen.x - 120f, Screen.height - screen.y - 14f, 240f, 28f);

        GUI.color = Color.black;
        GUI.Label(new Rect(rect.x + 1.5f, rect.y + 1.5f, rect.width, rect.height), feedbackText, feedbackStyle);
        GUI.color = IsChanneling ? new Color(0.55f, 1f, 0.6f) : new Color(1f, 0.85f, 0.4f);
        GUI.Label(rect, feedbackText, feedbackStyle);
        GUI.color = Color.white;
    }
}
