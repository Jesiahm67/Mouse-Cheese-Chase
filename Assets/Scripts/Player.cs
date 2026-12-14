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
    public Health HeartUI;


    [Header("Health")]
    public int Maximum_Health = 3;
    public int Health;


    [Header("Score")]
    public int Cheese_Collected = 0;
    public static int CurrentScore;
    public TextMeshPro ScoreText;

    [Header("Movement")]
    public float MaxSpeed = 20;
    public float SprintAccelerator = 2.5f;
    public float MoveSpeedIncreaseAmount = 1.5f;
    public float SpeedIncrease = 5f;
    public float speedtimer = 0f;
    private float currentSpeed;
    private float moveX;
    private float moveY;

    [Header("Jumping")]
    public float MaxJumpingForce = 30f;
    public ParticleSystem JumpDust;
    public AudioClip JumpSound;

    private const int MaxJumpsLeft = 2;
    private int jumpsLeft;

    [Header("Climbing")]
    public LayerMask ClimbableLayer;
    public float ClimbSpeed = 5f;
    public float SurfaceCheckDistance = 1f;
    public float WallCheckHeight = 0.5f;
    public float WallContactGraceTime = 0.3f;

    [Header("Wall Jump")]
    public float WallJumpLockDuration = 0.2f;


    [Header("Collider Sizes")]
    public Vector2 HorizontalColliderSize = new Vector2(0.3592974f, 0.1160876f);

    public Vector2 VerticalColliderSize = new Vector2(0.05110199f, 0.3226264f);

    private bool isGrounded;
    private bool isClimbing;
    private bool colliderIsVertical;
    private bool rightWall;
    private bool leftWall;

    public bool AreuDeadYet { get; private set; }

    private void Start()
    { 
         rb = GetComponent<Rigidbody2D>() ;
        capsule  = GetComponent<CapsuleCollider2D>()  ;

        Animator   = GetComponent<Animator>();
         SR  = GetComponent<SpriteRenderer>();

        if (PlayerAudioSource == null)
              PlayerAudioSource = GetComponent<AudioSource>();

        capsule.direction = CapsuleDirection2D.Horizontal;
        capsule.size = HorizontalColliderSize;

        colliderIsVertical = false;

        Health = Maximum_Health;
        if (HeartUI != null)
            HeartUI.SetHearts(Health);
        jumpsLeft = MaxJumpsLeft;
        currentSpeed = MaxSpeed;

        rb.gravityScale = 5f;

        UpdateHealth();
        UpdateScore();
        speedtimer += Time.fixedDeltaTime;
        if (speedtimer >= SpeedIncrease)
        {
            MaxSpeed += MoveSpeedIncreaseAmount;
            speedtimer = 0f;
        }
    }

    private void Update()
    {
        if (AreuDeadYet)
            return;


        if (Keyboard.current == null)
            return;

        ReadInput();
        UpdateMovementSpeed();
        UpdateClimbing();
        HandleJumping();
        UpdateAnimations();
    }


    private void UpdateClimbing()
    {
        rightWall = CheckWall(Vector2.right);
        leftWall = CheckWall(Vector2.left);

        isClimbing = false;

        rb.gravityScale = 5f;

        UpdateColliderDirection();
    }
    private void ReadInput()
    {
        moveX = 0f;
        moveY = 0f;

        if (!isClimbing)
        {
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
    private bool CheckWall(Vector2 direction)
    {
        Bounds bounds = capsule.bounds;

        float edgeX = direction.x > 0
            ? bounds.max.x
            : bounds.min.x;

        Vector2 origin = new Vector2(
            edgeX + direction.x * 0.03f,
            bounds.center.y
        );

        float[] verticalOffsets =
        {
        0f,
        0.2f,
        -0.2f
    };
        foreach (float offset in verticalOffsets)
        {
            Vector2 rayOrigin = origin + Vector2.up * offset;

            RaycastHit2D hit = Physics2D.Raycast(
                rayOrigin,
                direction,
                SurfaceCheckDistance,
                ClimbableLayer
            );

            if (hit.collider != null)
            {
                return true;
            }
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

        if (rightWall)
        {
            jumpDirection = new Vector2(-1f, 1f).normalized;

            SR.flipX = true;

            jumpsLeft = MaxJumpsLeft;
        }
        else if (leftWall)
        {
            jumpDirection = new Vector2(1f, 1f).normalized;

            SR.flipX = false;

            jumpsLeft = MaxJumpsLeft;
        }

        rb.linearVelocity = Vector2.zero;

        rb.AddForce(
            jumpDirection * MaxJumpingForce,
            ForceMode2D.Impulse
        );

        jumpsLeft--;

        if (JumpDust != null)
            JumpDust.Play();

        if (PlayerAudioSource != null &&
            JumpSound != null)
        {
            PlayerAudioSource.PlayOneShot(
                JumpSound
            );
        }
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
        if (collision.collider.CompareTag("Ground"))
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
        Playerscript.CurrentScore = Cheese_Collected;
        AreuDeadYet = true;
        SceneManager.LoadScene("Game Over");
    }

    public void UpdateHealth()
    {

    }
    public void TakeDamage(int damage)
    {
        if (AreuDeadYet)
            return;

        Health -= damage;
        Health = Mathf.Clamp(Health, 0, Maximum_Health);

        if (HeartUI != null)
            HeartUI.SetHearts(Health);

        UpdateHealth();

        if (Health <= 0)
        {
            Game_Over();
        }
    }
    public void UpdateScore()
    {
        if (ScoreText != null)
        {
            ScoreText.text = "Cheese: " + Cheese_Collected;
        }
    }
    public void CollectCheese()
    {
        Cheese_Collected++;

        CurrentScore = Cheese_Collected;

        if (CurrentScore > PlayerPrefs.GetInt("HighScore", 0))
        {
             PlayerPrefs.SetInt("HighScore", CurrentScore);
            PlayerPrefs.Save();
        }
        UpdateScore();
    }
}
