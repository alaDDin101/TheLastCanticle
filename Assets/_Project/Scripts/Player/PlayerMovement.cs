using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5.5f;
    [SerializeField] private float accelerationTime = 0.08f;
    [SerializeField] private float decelerationTime = 0.05f;
    [SerializeField] private float maxFallSpeed = 20f;

    [Header("Ledge Climb")]
    [SerializeField] private float ledgeCheckDistance = 0.65f;
    [SerializeField] private float ledgeClimbTime = 0.25f;
    [SerializeField] private float ledgeRegrabCooldown = 0.25f;
    [SerializeField] private float ledgeHangPauseTime = 0.08f;
    [SerializeField] private float ledgeAwayGraceTime = 0.15f;

    [Header("Jump")]
    [SerializeField] private float jumpVelocity = 13.8f;
    [SerializeField] [Range(0.05f, 1f)] private float jumpCutMultiplier = 0.45f;

    [Header("Jump Feel")]
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.1f;

    [Header("Beatific Step")]
    [SerializeField] private float beatificJumpVelocity = 12.5f;
    public bool BeatificUnlocked { get; set; }
    private bool beatificUsed;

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
    [Header("Drop Through")]
    [SerializeField] private float dropThroughDuration = 0.25f;
    private Transform facingMarker;
    private SpriteRenderer bodyRenderer;
    private bool isLedgeHanging;
    private bool isLedgeClimbingUp;
    private float ledgeEdgeX;
    private float ledgeTopY;
    private int ledgeDirection;
    private float ledgeClimbTimer;
    private float ledgeCooldownTimer;
    private Vector2 ledgeStartPosition;
    private Vector2 ledgeTargetPosition;
    private float ledgeHangTimer;
    private float recoilTimer;
    private float recoilVelocityX;
    private float knockbackTimer;
    private float knockbackVelocityX;
    private Collider2D[] ownColliders;
    private Collider2D ignoredPlatform;
    private float dropThroughTimer;

    private float defaultGravityScale;
    private PlayerHealth health;

    public int Facing { get; private set; } = 1;
    public bool IsLedgeHanging => isLedgeHanging;
    public bool IsOnLedge => isLedgeHanging || isLedgeClimbingUp;
    public Vector2 MoveInput => moveInput;


    public bool IsGrounded()
    {
        if (groundCheck == null)
        {
            return false;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] != ignoredPlatform)
            {
                return true;
            }
        }
        return false;
    }
    /// <summary>
    /// When true the player stands still: no horizontal movement, no turning, no jumping
    /// (for example while healing). Gravity still applies.
    /// </summary>
    public bool InputLocked { get; set; }
    public float MoveSpeedMultiplier { get; set; } = 1f;
    public bool JumpLocked { get; set; }



    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ownColliders = GetComponentsInChildren<Collider2D>();

        defaultGravityScale = rb.gravityScale;
        health = GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.Damaged += StopLedgeHang;
        }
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
    private void OnDisable()
    {
        EndDropThrough();
    }
    private void OnDestroy()
    {
        if (health != null)
        {
            health.Damaged -= StopLedgeHang;
        }
    }

    public void ClearJumpBuffer()
    {
        jumpBufferTimer = 0f;
        jumpCutRequested = false;
    }
    /// <summary>
    /// Clears jump/coyote state so input buffered while control was off
    /// (for example during death) cannot fire on respawn.
    /// </summary>
    public void ResetForRespawn()
    {
        EndDropThrough();

        StopLedgeHang();
        recoilTimer = 0f;
        recoilVelocityX = 0f;
        knockbackTimer = 0f;
        knockbackVelocityX = 0f;
        jumpBufferTimer = 0f;
        coyoteTimer = 0f;
        isJumping = false;
        jumpCutApplied = false;
        jumpCutRequested = false;
        jumpLockUntilAirborne = false;
        beatificUsed = false;
    }
    public void ApplyPogoBounce(float bounceVelocity)
    {
        if (rb == null)
        {
            return;
        }

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounceVelocity);
        coyoteTimer = 0f;
        jumpBufferTimer = 0f;
        isJumping = false;
        jumpCutApplied = false;
        jumpCutRequested = false;
        jumpLockUntilAirborne = true;
        recoilTimer = 0f;
        recoilVelocityX = 0f;
        knockbackTimer = 0f;
        knockbackVelocityX = 0f;
    }
    public void ApplyAttackRecoil(int direction, float speed, float duration)
    {
        if (rb == null || IsOnLedge)
        {
            return;
        }

        recoilVelocityX = direction * speed;
        recoilTimer = duration;
        rb.linearVelocity = new Vector2(recoilVelocityX, rb.linearVelocity.y);
    }

    public void ApplyDamageKnockback(int direction, float speed, float upSpeed, float duration)
    {
        if (rb == null)
        {
            return;
        }

        StopLedgeHang();
        knockbackVelocityX = direction * speed;
        knockbackTimer = duration;
        recoilTimer = 0f;
        recoilVelocityX = 0f;
        jumpBufferTimer = 0f;
        rb.linearVelocity = new Vector2(knockbackVelocityX, upSpeed);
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
    private bool TryStartLedgeHang(bool isGrounded, float horizontalInput)
    {
        if (isGrounded || InputLocked || JumpLocked || ledgeCooldownTimer > 0f)
        {
            return false;
        }

        if (horizontalInput * Facing <= 0f || rb.linearVelocity.y > 3f)
        {
            return false;
        }

        Vector2 origin = rb.position + Vector2.up * 0.15f;
        RaycastHit2D hit = Physics2D.Raycast(
            origin,
            Vector2.right * Facing,
            ledgeCheckDistance,
            groundLayer
        );

        if (hit.collider == null)
        {
            return false;
        }

        float topY = hit.collider.bounds.max.y;
        float edgeX = Facing > 0
            ? hit.collider.bounds.min.x
            : hit.collider.bounds.max.x;

        float topOffset = topY - rb.position.y;
        if (topOffset < 0.05f || topOffset > 0.85f)
        {
            return false;
        }

        Vector2 aboveLedge = new Vector2(
            edgeX + Facing * 0.45f,
            topY + 0.55f
        );
        if (Physics2D.OverlapCircle(aboveLedge, 0.32f, groundLayer) != null)
        {
            return false;
        }

        isLedgeHanging = true;
        ledgeHangTimer = 0f;
        ledgeDirection = Facing;
        ledgeEdgeX = edgeX;
        ledgeTopY = topY;
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
        rb.position = new Vector2(edgeX - Facing * 0.43f, topY - 0.38f);
        jumpBufferTimer = 0f;
        coyoteTimer = 0f;
        isJumping = false;
        jumpCutApplied = false;
        jumpCutRequested = false;
        return true;
    }

    public void StopLedgeHang()
    {
        if (!isLedgeHanging && !isLedgeClimbingUp)
        {
            return;
        }

        isLedgeHanging = false;
        isLedgeClimbingUp = false;
        ledgeCooldownTimer = ledgeRegrabCooldown;
        if (rb != null)
        {
            rb.gravityScale = defaultGravityScale;
        }
    }

    private void StartLedgeClimbUp()
    {
        isLedgeHanging = false;
        isLedgeClimbingUp = true;
        ledgeClimbTimer = 0f;
        ledgeStartPosition = rb.position;
        ledgeTargetPosition = new Vector2(
            ledgeEdgeX + ledgeDirection * 0.48f,
            ledgeTopY + 0.56f
        );
        jumpBufferTimer = 0f;
    }

    private void UpdateLedgeClimbUp()
    {
        ledgeClimbTimer += Time.fixedDeltaTime;
        float t = Mathf.Clamp01(
            ledgeClimbTimer / Mathf.Max(0.01f, ledgeClimbTime)
        );
        rb.MovePosition(Vector2.Lerp(
            ledgeStartPosition,
            ledgeTargetPosition,
            t
        ));
        rb.linearVelocity = Vector2.zero;

        if (t >= 1f)
        {
            isLedgeClimbingUp = false;
            rb.gravityScale = defaultGravityScale;
            rb.linearVelocity = Vector2.zero;
        }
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
        ledgeCooldownTimer = Mathf.Max(
            0f,
            ledgeCooldownTimer - Time.fixedDeltaTime
        );

        float horizontalInput =
            Mathf.Abs(moveInput.x) > 0.01f ? moveInput.x : 0f;
        float verticalInput =
            Mathf.Abs(moveInput.y) > 0.01f ? moveInput.y : 0f;

        if (InputLocked)
        {
            horizontalInput = 0f;
            jumpBufferTimer = 0f;
            StopLedgeHang();
            recoilTimer = 0f;
            recoilVelocityX = 0f;
            knockbackTimer = 0f;
            knockbackVelocityX = 0f;
        }
        if (dropThroughTimer > 0f)
        {
            dropThroughTimer -= Time.fixedDeltaTime;
            if (dropThroughTimer <= 0f)
            {
                EndDropThrough();
            }
        }

        if (isGrounded && !InputLocked && !JumpLocked && !IsOnLedge
                    && knockbackTimer <= 0f
            && verticalInput < -0.5f && jumpBufferTimer > 0f
            && TryDropThrough())
        {
            TickJumpBuffer();
            return;
        }

        if (isLedgeClimbingUp)
        {
            UpdateLedgeClimbUp();
            TickJumpBuffer();
            return;
        }

        if (isLedgeHanging)
        {
            rb.linearVelocity = Vector2.zero;
            ledgeHangTimer += Time.fixedDeltaTime;

            bool holdingToward = horizontalInput * ledgeDirection > 0.5f;
            bool holdingAway = horizontalInput * ledgeDirection < -0.5f;

            if (verticalInput < -0.5f)
            {
                StopLedgeHang();
                rb.linearVelocity = new Vector2(0f, -1f);
            }
            else if (jumpBufferTimer > 0f && holdingAway)
            {
                // Wall jump not implemented yet: drop with push away.
                StopLedgeHang();
                rb.linearVelocity = new Vector2(
                    -ledgeDirection * moveSpeed * 0.6f,
                    -1f
                );
                jumpBufferTimer = 0f;
            }
            else if (ledgeHangTimer >= ledgeHangPauseTime &&
                     (holdingToward ||
                      verticalInput > 0.5f ||
                      jumpBufferTimer > 0f))
            {
                StartLedgeClimbUp();
            }
            else if (ledgeHangTimer >= ledgeAwayGraceTime && holdingAway)
            {
                StopLedgeHang();
                rb.linearVelocity = new Vector2(0f, -1f);
            }

            TickJumpBuffer();
            return;
        }
        if (knockbackTimer > 0f)
        {
            knockbackTimer = Mathf.Max(0f, knockbackTimer - Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(
                knockbackVelocityX,
                rb.linearVelocity.y
            );
            TickJumpBuffer();
            return;
        }
        if (recoilTimer > 0f)
        {
            recoilTimer = Mathf.Max(0f, recoilTimer - Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(recoilVelocityX, rb.linearVelocity.y);
            TryConsumeJump();
            ApplyJumpCut();
            if (rb.linearVelocity.y < -maxFallSpeed)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, -maxFallSpeed);
            }
            TickJumpBuffer();
            return;
        }

        if (horizontalInput > 0f)
        {
            SetFacing(1);
        }
        else if (horizontalInput < 0f)
        {
            SetFacing(-1);
        }

        if (TryStartLedgeHang(isGrounded, horizontalInput))
        {
            TickJumpBuffer();
            return;
        }

        float targetSpeed = horizontalInput * moveSpeed * MoveSpeedMultiplier;
        float rampTime = horizontalInput != 0f
            ? accelerationTime
            : decelerationTime;
        float newHorizontalSpeed = Mathf.MoveTowards(
            rb.linearVelocity.x,
            targetSpeed,
            moveSpeed / Mathf.Max(0.01f, rampTime) * Time.fixedDeltaTime
        );

        rb.linearVelocity = new Vector2(
            newHorizontalSpeed,
            rb.linearVelocity.y
        );

        TryConsumeJump();
        ApplyJumpCut();

        if (rb.linearVelocity.y < -maxFallSpeed)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                -maxFallSpeed
            );
        }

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
            beatificUsed = false;
        }
        else
        {
            coyoteTimer = Mathf.Max(0f, coyoteTimer - Time.fixedDeltaTime);
        }
    }

    private void TryConsumeJump()
    {
        if (JumpLocked)
        {
            jumpBufferTimer = 0f;
            return;
        }
        if (jumpBufferTimer <= 0f)
        {
            return;
        }

        bool groundJump = coyoteTimer > 0f;
        bool beatificJump = !groundJump && BeatificUnlocked && !beatificUsed;
        if (!groundJump && !beatificJump)
        {
            return;
        }

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            groundJump ? jumpVelocity : beatificJumpVelocity
        );

        if (beatificJump)
        {
            beatificUsed = true;
            GlyphSlab.Spawn(rb.position + Vector2.down * 0.65f);
        }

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
    private bool TryDropThrough()
    {
        if (groundCheck == null || rb.linearVelocity.y > 0.5f)
        {
            return false;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
        for (int i = 0; i < hits.Length; i++)
        {
            PlatformEffector2D effector =
                hits[i].GetComponent<PlatformEffector2D>();
            if (effector == null || !effector.useOneWay)
            {
                continue;
            }
            if (groundCheck.position.y < hits[i].bounds.max.y - 0.1f)
            {
                continue;
            }

            ignoredPlatform = hits[i];
            dropThroughTimer = dropThroughDuration;
            for (int j = 0; j < ownColliders.Length; j++)
            {
                if (!ownColliders[j].isTrigger)
                {
                    Physics2D.IgnoreCollision(
                        ownColliders[j], ignoredPlatform, true);
                }
            }

            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
            jumpLockUntilAirborne = true;
            ledgeCooldownTimer = Mathf.Max(
                ledgeCooldownTimer, dropThroughDuration);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -2f);
            return true;
        }
        return false;
    }

    private void EndDropThrough()
    {
        if (ignoredPlatform != null && ownColliders != null)
        {
            for (int i = 0; i < ownColliders.Length; i++)
            {
                if (!ownColliders[i].isTrigger)
                {
                    Physics2D.IgnoreCollision(
                        ownColliders[i], ignoredPlatform, false);
                }
            }
        }
        ignoredPlatform = null;
        dropThroughTimer = 0f;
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
