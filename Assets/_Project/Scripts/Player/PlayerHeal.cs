using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerHealth))]
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerAttack))]
public class PlayerHeal : MonoBehaviour
{
    [Header("Recollection")]
    [SerializeField] private int maxResource = 100;
    [SerializeField] private int resourcePerHit = 20;

    [Header("Litany")]
    [SerializeField] private int healCost = 50;
    [SerializeField] private int healAmount = 1;
    [SerializeField] private float drainPerSecond = 50f;
    [SerializeField] private float slowWalkMultiplier = 0.4f;

    [Header("Feedback")]
    [SerializeField] private float feedbackDuration = 1.2f;

    private PlayerHealth health;
    private PlayerMovement movement;
    private PlayerAttack attack;
    private PlayerInput playerInput;
    private InputAction healAction;
    private InputAction jumpAction;
    private InputAction attackAction;
    private float resource;
    private float chantProgress;
    private string feedbackText = string.Empty;
    private float feedbackTimer;
    private GUIStyle feedbackStyle;
    private Camera feedbackCamera;

    public int MaxResource => maxResource;
    public int Resource => Mathf.FloorToInt(resource);
    public int HealCost => healCost;
    public void RestoreRecollection(int value)
    {
        SetResource(value);
    }
    public bool IsChanneling { get; private set; }
    public bool IsChanting => IsChanneling;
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
        CacheActions();
    }

    private void OnDisable()
    {
        attack.SwingHit -= OnSwingHit;
        health.Damaged -= OnDamaged;
        health.Died -= OnDied;
        health.Respawned -= OnRespawned;
        StopChant(false);
    }

    private void Update()
    {
        CacheActions();
        if (feedbackTimer > 0f) feedbackTimer -= Time.deltaTime;
        if (!IsChanneling)
        {
            if (healAction != null && healAction.WasPressedThisFrame())
                TryStartChant();
            return;
        }
        bool cancelPressed =
            (jumpAction != null && jumpAction.WasPressedThisFrame())
            || (attackAction != null && attackAction.WasPressedThisFrame());
        if (health.IsDead || healAction == null || !healAction.IsPressed()
            || cancelPressed || movement.IsOnLedge || !movement.IsGrounded())
        {
            StopChant(true);
            return;
        }
        DrainChant(Time.deltaTime);
    }

    private void OnSwingHit(int amount)
    {
        if (!health.IsDead) SetResource(resource + amount);
    }

    public void AddRecollection(int amount)
    {
        SetResource(resource + amount);
    }

    private void TryStartChant()
    {
        if (health.IsDead || attack.IsAttacking) return;
        if (movement.IsOnLedge || !movement.IsGrounded())
        {
            ShowFeedback("Litany needs solid ground");
            return;
        }
        if (health.CurrentHealth >= health.MaxHealth)
        {
            ShowFeedback("Health full");
            return;
        }
        if (resource < healCost)
        {
            ShowFeedback("Not enough Recollection");
            return;
        }
        IsChanneling = true;
        chantProgress = 0f;
        movement.MoveSpeedMultiplier = slowWalkMultiplier;
        movement.JumpLocked = true;
        attack.InputLocked = true;
        ShowFeedback("Chanting Litany...", 10f);
    }

    private void DrainChant(float deltaTime)
    {
        float remaining = healCost - chantProgress;
        float drain = Mathf.Min(drainPerSecond * deltaTime, resource, remaining);
        if (drain <= 0f)
        {
            StopChant(true);
            return;
        }
        chantProgress += drain;
        SetResource(resource - drain);
        if (chantProgress < healCost - 0.001f) return;
        chantProgress = 0f;
        HealsCompleted++;
        health.Heal(healAmount);
        ShowFeedback("Healed", 10f);
        if (health.CurrentHealth >= health.MaxHealth || resource < healCost)
        {
            StopChant(false);
            ShowFeedback("Healed");
        }
    }

    private void StopChant(bool cancelled)
    {
        if (!IsChanneling) return;
        IsChanneling = false;
        chantProgress = 0f;
        movement.MoveSpeedMultiplier = 1f;
        movement.JumpLocked = false;
        attack.InputLocked = false;
        if (cancelled)
        {
            HealsCancelled++;
            ShowFeedback("Litany interrupted");
        }
    }

    private void OnDamaged() { StopChant(true); }
    private void OnDied() { StopChant(false); }
    private void OnRespawned() { StopChant(false); }

    private void SetResource(float value)
    {
        int before = Resource;
        resource = Mathf.Clamp(value, 0f, maxResource);
        if (Resource != before) ResourceChanged?.Invoke(Resource, maxResource);
    }

    private void ShowFeedback(string text, float duration = -1f)
    {
        feedbackText = text;
        feedbackTimer = duration > 0f ? duration : feedbackDuration;
    }

    private void CacheActions()
    {
        if (playerInput == null) playerInput = GetComponent<PlayerInput>();
        if (playerInput == null || playerInput.actions == null) return;
        healAction ??= playerInput.actions.FindAction("Heal");
        jumpAction ??= playerInput.actions.FindAction("Jump");
        attackAction ??= playerInput.actions.FindAction("Attack");
    }

    private void OnGUI()
    {
        if (feedbackTimer <= 0f || string.IsNullOrEmpty(feedbackText) || health.IsDead) return;
        if (feedbackCamera == null)
            feedbackCamera = Camera.main != null ? Camera.main : FindAnyObjectByType<Camera>();
        if (feedbackCamera == null) return;
        if (feedbackStyle == null)
        {
            feedbackStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 18,
                fontStyle = FontStyle.Bold
            };
        }
        Vector3 screen = feedbackCamera.WorldToScreenPoint(transform.position + Vector3.up * 1.4f);
        Rect rect = new Rect(screen.x - 120f, Screen.height - screen.y - 14f, 240f, 28f);
        GUI.color = Color.black;
        GUI.Label(new Rect(rect.x + 1.5f, rect.y + 1.5f, rect.width, rect.height), feedbackText, feedbackStyle);
        GUI.color = IsChanneling ? new Color(0.55f, 1f, 0.6f) : new Color(1f, 0.85f, 0.4f);
        GUI.Label(rect, feedbackText, feedbackStyle);
        GUI.color = Color.white;
    }
}