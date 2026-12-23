using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;

    [Header("Jump")]
    [SerializeField] private float jumpVelocity = 13.8f;
    [SerializeField] [Range(0.05f, 1f)] private float jumpCutMultiplier = 0.45f;

    [Header("Jump Feel")]
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.1f;

    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckRadius = 0.16f;

    private Rigidbody2D rb;
    private PlayerInput playerInput;
    private InputAction jumpAction;
    private Vector2 moveInput;
    private bool jumpHeld;
    private bool jumpCutRequested;
    private bool isJumping;
    private bool jumpCutApplied;
    private bool jumpLockUntilAirborne;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private Transform facingMarker;
    private SpriteRenderer bodyRenderer;

    public int Facing { get; private set; } = 1;

    public bool IsGrounded()
    {
        if (groundCheck == null)
        {
            return false;
        }

        return Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }

    /// <summary>
    /// When true the player stands still: no horizontal movement, no turning, no jumping
    /// (for example while healing). Gravity still applies.
    /// </summary>
    public bool InputLocked { get; set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();

        if (groundCheck == null)
        {
            Transform foundCheck = transform.Find("GroundCheck");
            if (foundCheck != null)
            {
                groundCheck = foundCheck;
            }
        }

        Transform visual = transform.Find("Visual");
        if (visual != null)
        {
            bodyRenderer = visual.GetComponent<SpriteRenderer>();
        }

        EnsureFacingMarker();
        ApplyFacingVisual();
    }

    private void OnEnable()
    {
        CacheJumpAction();
    }

    /// <summary>
    /// Clears jump/coyote state so input buffered while control was off
    /// (for example during death) cannot fire on respawn.
    /// </summary>
    public void ResetForRespawn()
    {
        jumpBufferTimer = 0f;
        coyoteTimer = 0f;
        isJumping = false;
        jumpCutApplied = false;
        jumpCutRequested = false;
        jumpLockUntilAirborne = false;
    }

    /// <summary>
    /// Restores facing after a hazard recovery so look-ahead matches the
    /// last safe stand instead of the direction the player fell.
    /// </summary>
    public void RestoreFacing(int direction)
    {
        Facing = direction >= 0 ? 1 : -1;
        ApplyFacingVisual();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        SetJumpHeld(value.isPressed);

        if (value.isPressed)
        {
            jumpBufferTimer = jumpBufferTime;
        }
    }

    private void Update()
    {
        CacheJumpAction();
        if (jumpAction == null)
        {
            return;
        }

        // Poll hold state so a tap/release still cuts the jump even if
        // PlayerInput only forwards the press callback.
        SetJumpHeld(jumpAction.IsPressed());
        if (jumpAction.WasPressedThisFrame())
        {
            jumpBufferTimer = jumpBufferTime;
        }
    }

    private void SetJumpHeld(bool held)
    {
        if (jumpHeld && !held)
        {
            // Latch the release so a quick re-press cannot skip the jump cut.
            jumpCutRequested = true;
        }

        jumpHeld = held;
    }

    private void CacheJumpAction()
    {
        if (jumpAction != null)
        {
            return;
        }

        if (playerInput == null)
        {
            playerInput = GetComponent<PlayerInput>();
        }

        if (playerInput != null && playerInput.actions != null)
        {
            jumpAction = playerInput.actions.FindAction("Jump");
        }
    }

    private void FixedUpdate()
    {
        bool isGrounded = IsGrounded();
        UpdateCoyoteAndJumpLock(isGrounded);

        // Immediate horizontal movement and stopping.
        float horizontalInput =
            Mathf.Abs(moveInput.x) > 0.01f ? moveInput.x : 0f;

        if (InputLocked)
        {
            horizontalInput = 0f;
            jumpBufferTimer = 0f;
        }

        if (horizontalInput > 0f)
        {
            SetFacing(1);
        }
        else if (horizontalInput < 0f)
        {
            SetFacing(-1);
        }

        rb.linearVelocity = new Vector2(
            horizontalInput * moveSpeed,
            rb.linearVelocity.y
        );

        TryConsumeJump();
        ApplyJumpCut();
        TickJumpBuffer();
    }

    private void UpdateCoyoteAndJumpLock(bool isGrounded)
    {
        if (jumpLockUntilAirborne && !isGrounded)
        {
            jumpLockUntilAirborne = false;
        }

        if (isGrounded && !jumpLockUntilAirborne)
        {
            coyoteTimer = coyoteTime;
            isJumping = false;
            jumpCutApplied = false;
        }
        else
        {
            coyoteTimer = Mathf.Max(0f, coyoteTimer - Time.fixedDeltaTime);
        }
    }

    private void TryConsumeJump()
    {
        bool canJump = coyoteTimer > 0f;
        if (jumpBufferTimer <= 0f || !canJump)
        {
            return;
        }

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            jumpVelocity
        );

        jumpBufferTimer = 0f;
        coyoteTimer = 0f;
        isJumping = true;
        jumpCutApplied = false;
        jumpCutRequested = !jumpHeld;
        jumpLockUntilAirborne = true;
    }

    private void ApplyJumpCut()
    {
        // Cut only once, and only while rising from a jump.
        if (!isJumping || jumpCutApplied || !jumpCutRequested)
        {
            return;
        }

        if (rb.linearVelocity.y <= 0f)
        {
            return;
        }

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            rb.linearVelocity.y * jumpCutMultiplier
        );
        jumpCutApplied = true;
    }

    private void TickJumpBuffer()
    {
        if (jumpBufferTimer > 0f)
        {
            jumpBufferTimer = Mathf.Max(0f, jumpBufferTimer - Time.fixedDeltaTime);
        }
    }

    private void SetFacing(int direction)
    {
        if (Facing == direction)
        {
            return;
        }

        Facing = direction;
        ApplyFacingVisual();
    }

    private void EnsureFacingMarker()
    {
        Transform existing = transform.Find("FacingMarker");
        if (existing != null)
        {
            facingMarker = existing;
            return;
        }

        // The marker is drawn as a short steel blade pointing the way the player faces.
        GameObject marker = new GameObject("FacingMarker");
        marker.transform.SetParent(transform, false);
        marker.transform.localScale = new Vector3(0.4f, 0.1f, 1f);

        SpriteRenderer renderer = marker.AddComponent<SpriteRenderer>();
        if (bodyRenderer != null)
        {
            renderer.sharedMaterial = bodyRenderer.sharedMaterial;
            renderer.sortingOrder = bodyRenderer.sortingOrder + 1;
        }

        renderer.sprite = CreateWhiteSprite();
        renderer.color = new Color(0.82f, 0.87f, 0.95f, 1f);
        facingMarker = marker.transform;
    }

    private static Sprite CreateWhiteSprite()
    {
        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        texture.filterMode = FilterMode.Point;
        return Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
    }

    private void ApplyFacingVisual()
    {
        if (facingMarker == null)
        {
            return;
        }

        facingMarker.localPosition = new Vector3(0.58f * Facing, -0.05f, 0f);

        // The character art is drawn facing right; mirror it when facing left.
        if (bodyRenderer != null)
        {
            bodyRenderer.flipX = Facing < 0;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            groundCheck.position,
            groundCheckRadius
        );
    }
}
