
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(CapsuleCollider2D))]

public class Playerscript : MonoBehaviour
{
    [Header("Components")]
    public AudioSource PlayerAudioSource;
    public Animator Animator;
    public SpriteRenderer SR;

    private Rigidbody2D rb;
    private CapsuleCollider2D capsule;

    [Header("Health")]
    public int Maximum_Health = 100;
    public int Health;
    public TextMeshPro HealthText;

    [Header("Timer")]
    public float Gaming_Time = 300f;
    public TextMeshPro Timer;

    private bool Times_Up;

    [Header("Score")]
    public int Cheese_Collected = 0;

    [Header("Movement")]
    public float MaxSpeed = 20f;
    public float SprintAccelerator = 2.5f;

    private float currentSpeed;
    private float moveX;
    private float moveY;

    [Header("Jumping")]
    public float MaxJumpingForce = 5f;
    public ParticleSystem JumpDust;
    public AudioClip JumpSound;

    private const int MaxJumpsLeft = 2;
    private int jumpsLeft;

    [Header("Climbing")]
    public LayerMask ClimbableLayer;
    public float ClimbSpeed = 5f;
    public float SurfaceCheckDistance = 0.35f;
    public float WallCheckHeight = 0.5f;

    [Header("Wall Jump")]
    public float WallJumpLockDuration = 0.2f;
    private float wallJumpLockUntil;

    [Header("Collider Sizes")]
    public Vector2 HorizontalColliderSize =
        new Vector2(0.3746144f, 0.1527142f);

    public Vector2 VerticalColliderSize =
        new Vector2(0.06048782f, 0.2660274f);

    private bool isGrounded;
    private bool isClimbing;
    private bool colliderIsVertical;
    private bool rightWall;
    private bool leftWall;

    public bool AreuDeadYet { get; private set; }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        capsule = GetComponent<CapsuleCollider2D>();

        Animator = GetComponent<Animator>();
        SR = GetComponent<SpriteRenderer>();

        if (PlayerAudioSource == null)
            PlayerAudioSource = GetComponent<AudioSource>();

        capsule.direction = CapsuleDirection2D.Horizontal;
        capsule.size = HorizontalColliderSize;

        colliderIsVertical = false;

        Health = Maximum_Health;
        jumpsLeft = MaxJumpsLeft;
        currentSpeed = MaxSpeed;

        rb.gravityScale = 1f;

        UpdateHealth();
    }

    private void Update()
    {
        if (AreuDeadYet)
            return;

        UpdateTimer();

        if (Times_Up)
            return;

        if (Keyboard.current == null)
            return;

        ReadInput();
        UpdateMovementSpeed();
        UpdateClimbing();
        HandleJumping();
        UpdateAnimations();
    }

   private void UpdateTimer()
    {
        if (!Times_Up)
        {
            Gaming_Time -= Time.deltaTime;

            if (Gaming_Time <= 0f)
            {
                Gaming_Time = 0f;
                Times_Up = true;
                Game_Over();
                return;
            }
        }

        if (Timer != null)
        {
            Timer.text = "Time Left: " +
                Mathf.CeilToInt(Gaming_Time);
        }
    }

    private void ReadInput()
    {
        moveX = 0f;
        moveY = 0f;

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            moveX = -1f;
            SR.flipX = true;
        }
        else if (Keyboard.current.rightArrowKey.isPressed)
        {
            moveX = 1f;
            SR.flipX = false;
        }

        if (Keyboard.current.upArrowKey.isPressed)
            moveY = 1f;

        if (Keyboard.current.downArrowKey.isPressed)
            moveY = -1f;
    }

    private void UpdateMovementSpeed()
    {
        currentSpeed = MaxSpeed;

        if (Keyboard.current.shiftKey.isPressed)
            currentSpeed *= SprintAccelerator;
    }

    private void UpdateClimbing()
    {
        bool touchingRightWall = CheckWall(Vector2.right);
        bool touchingLeftWall = CheckWall(Vector2.left);

        rightWall = touchingRightWall;
        leftWall = touchingLeftWall;

        bool touchingWall = touchingRightWall || touchingLeftWall;

        isClimbing =
            touchingWall &&
            !isGrounded &&
            Time.time >= wallJumpLockUntil;

        rb.gravityScale = isClimbing ? 0f : 1f;

        UpdateColliderDirection();
    }

    private bool CheckWall(Vector2 direction)
    {
        Bounds bounds = capsule.bounds;

        float startX = direction.x > 0f
            ? bounds.max.x + 0.02f
            : bounds.min.x - 0.02f;

        for (int i = -1; i <= 1; i++)
        {
            Vector2 origin = new Vector2(
                startX,
                bounds.center.y + i * WallCheckHeight * 0.5f
            );

            RaycastHit2D hit = Physics2D.Raycast(
                origin,
                direction,
                SurfaceCheckDistance,
                ClimbableLayer
            );

            if (hit.collider != null)
                return true;
        }

        return false;
    }

    private void UpdateColliderDirection()
    {
        if (isClimbing == colliderIsVertical)
            return;

        if (isClimbing)
        {
            capsule.direction = CapsuleDirection2D.Vertical;
            capsule.size = VerticalColliderSize;

            colliderIsVertical = true;
        }
        else
        {
            capsule.direction = CapsuleDirection2D.Horizontal;
            capsule.size = HorizontalColliderSize;

            colliderIsVertical = false;
        }
    }

   
    private void HandleJumping()
    {
        if (!Keyboard.current.spaceKey.wasPressedThisFrame)
            return;

        if (jumpsLeft <= 0)
            return;

        Vector2 jumpDirection = Vector2.up;

        if (isClimbing)
        {
            jumpDirection = rightWall
                ? Vector2.left
                : Vector2.right;

            isClimbing = false;
            wallJumpLockUntil = Time.time + WallJumpLockDuration;

            rb.gravityScale = 1f;

            UpdateColliderDirection();
        }

        rb.linearVelocity = Vector2.zero;

        rb.AddForce(
            jumpDirection * MaxJumpingForce,
            ForceMode2D.Impulse
        );

        jumpsLeft--;

        if (JumpDust != null)
            JumpDust.Play();

        if (PlayerAudioSource != null && JumpSound != null)
            PlayerAudioSource.PlayOneShot(JumpSound);
    }

    private void UpdateAnimations()
    {
        Animator.SetFloat(
            "Speed",
            Mathf.Abs(moveX),
            0.1f,
            Time.deltaTime
        );

        Animator.SetBool("Grounded", isGrounded);

        Animator.SetFloat(
            "VerticalVelocity",
            rb.linearVelocity.y
        );

        Animator.SetBool("Climbing", isClimbing);
    }

    private void FixedUpdate()
    {
        if (AreuDeadYet)
            return;

        if (isClimbing)
        {
            rb.linearVelocity = new Vector2(
                0f,
                moveY * ClimbSpeed
            );
        }
        else
        {
            rb.linearVelocity = new Vector2(
                moveX * currentSpeed,
                rb.linearVelocity.y
            );
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckGround(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        CheckGround(collision);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = false;
    }

    private void CheckGround(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Ground"))
            return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector2 normal = collision.GetContact(i).normal;

            if (normal.y > 0.5f)
            {
                isGrounded = true;
                jumpsLeft = MaxJumpsLeft;
                return;
            }
        }
    }

    private void Game_Over()
    {
        AreuDeadYet = true;
        SceneManager.LoadScene("Game_Over");
    }

    public void UpdateHealth()
    {
        if (HealthText != null)
        {
            HealthText.text = "Health: " + Health;
        }
    }
}
