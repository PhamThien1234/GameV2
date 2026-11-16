using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    
    [Header("Jump Settings")]
    public float jumpForce = 12f;
    public int maxJumps = 2;
    private int jumpCount = 0;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 moveInput;
    private PlayerStats stats;
    private PlayerCombat combat;
    
    private bool isGrounded;
    private bool isFacingRight = true;
    private bool isRunning;

    private float mobileMoveInput = 0f;
    private bool isMobileRunning = false;

    [Header("Coyote Time")]
    public float coyoteTime = 0.1f;
    private float coyoteTimeCounter = 0f;

    private PlayerInput playerInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        playerInput = GetComponent<PlayerInput>();
        stats = GetComponent<PlayerStats>();
        combat = GetComponent<PlayerCombat>();
        // ktCpnt
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void Update()
    {
        CheckGrounded();
        
        if ((stats != null && stats.IsDead) || (combat != null && combat.IsUsingSkill))
        {
            if (anim != null)
            {
                anim.SetFloat("Speed", 0f);
                anim.SetBool("IsGrounded", isGrounded);
                anim.SetFloat("yVelocity", rb.linearVelocity.y);
            }
            return;
        }

        bool keyboardSprint = false;
        if (playerInput != null && playerInput.actions != null)
        {
            keyboardSprint = playerInput.actions["Sprint"].IsPressed();
        }

        isRunning = keyboardSprint || isMobileRunning;

        UpdateAnimations();
    }

    private void FixedUpdate()
    {
        if ((stats != null && stats.IsDead) || (combat != null && combat.IsUsingSkill))
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }
        Move();
    }

    public void SetMobileMoveInput(float dirX, bool running)
    {
        mobileMoveInput = dirX;
        isMobileRunning = running;
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            PerformJump();
        }
    }

    public void PerformJump()
    {
        if ((stats != null && stats.IsDead) || (combat != null && combat.IsUsingSkill)) return;

        if (jumpCount < maxJumps)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpCount++;
            
            if (anim != null)
            {
                anim.Play("Jump", 0, 0f);
            }
        }
    }

    private void Move()
    {
        float effectiveInputX = Mathf.Abs(mobileMoveInput) > 0.01f ? mobileMoveInput : moveInput.x;
        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        rb.linearVelocity = new Vector2(effectiveInputX * currentSpeed, rb.linearVelocity.y);

        if (effectiveInputX > 0 && !isFacingRight)
        {
            Flip();
        }
        else if (effectiveInputX < 0 && isFacingRight)
        {
            Flip();
        }
    }

    private void CheckGrounded()
    {
        if (groundCheck != null)
        {
            bool hitGround = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

            if (hitGround)
            {
                coyoteTimeCounter = coyoteTime;
                isGrounded = true;

                if (rb.linearVelocity.y <= 0.1f)
                {
                    jumpCount = 0;
                }
            }
            else
            {
                coyoteTimeCounter -= Time.deltaTime;
                if (coyoteTimeCounter <= 0f)
                {
                    isGrounded = false;
                    
                    if (jumpCount == 0)
                    {
                        jumpCount = 1;
                    }
                }
            }
        }
        else
        {
            Debug.LogWarning("Bạn chưa gán object GroundCheck vào PlayerController!");
        }
    }

    private void UpdateAnimations()
    {
        if (anim != null)
        {
            float effectiveInputX = Mathf.Abs(mobileMoveInput) > 0.01f ? mobileMoveInput : moveInput.x;
            anim.SetFloat("Speed", Mathf.Abs(effectiveInputX * (isRunning ? 2f : 1f))); 
            
            anim.SetBool("IsGrounded", isGrounded);
            anim.SetFloat("yVelocity", rb.linearVelocity.y);
        }
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1f;
        transform.localScale = localScale;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
