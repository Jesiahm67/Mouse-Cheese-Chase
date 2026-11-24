using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class Playerscript : MonoBehaviour
{
    public AudioSource PlayerAudioSource;

    [Header("Components")]
    public Animator Animator;
    public SpriteRenderer SR;

    [Header("Health")]
    public int Maximum_Health = 100;
    public int Health;
    public TextMeshPro HealthText;

    [Header("Time")]
    public float Gaming_Time = 300f;
    private bool Times_Up = false;
    public TextMeshPro Timer;

    [Header("Score")]
    public int ZombiesKilled = 0;

    [Header("Movement")]
    public float MaxSpeed = 20f;
    public float SprintAccelerator = 2.5f;

    [Header("Jumping")]
    public float MaxJumpingForce = 5f;
    public ParticleSystem JumpDust;
    public AudioClip JumpSound;

    public bool AreuDead { get; private set; }

    private Vector3 normalScale;
    private Rigidbody2D rb;

    private float moveX;
    private float currentSpeed;

    private int jumpsLeft;
    private const int MaxJumpsLeft = 2;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();
        SR = GetComponent<SpriteRenderer>();

        if (PlayerAudioSource == null)
        {
            PlayerAudioSource = GetComponent<AudioSource>();
        }

        Health = Maximum_Health;
        currentSpeed = MaxSpeed;

        normalScale = SR.transform.localScale;

        jumpsLeft = MaxJumpsLeft;
        AreuDead = false;

        UpdateHealth();
    }

    void Update()
    {
        if (!Times_Up)
        {
            Gaming_Time -= Time.deltaTime;

            if (Gaming_Time <= 0)
            {
                Gaming_Time = 0;
                Times_Up = true;
                Game_Over();
            }
        }

        if (Timer != null)
        {
            Timer.text = "Time: " + Mathf.CeilToInt(Gaming_Time);
        }

        if (AreuDead)
            return;

        if (Keyboard.current == null)
            return;

        moveX = 0f;

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            moveX = -1f;
            SR.flipX = true;
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            moveX = 1f;
            SR.flipX = false;
        }

        Animator.SetFloat("Speed", Mathf.Abs(moveX));

        currentSpeed = MaxSpeed;

        if (Keyboard.current.shiftKey.isPressed)
        {
            currentSpeed *= SprintAccelerator;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame &&
            jumpsLeft > 0)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                MaxJumpingForce
            );

            jumpsLeft--;

            SR.transform.localScale = new Vector3(
                normalScale.x * 0.95f,
                normalScale.y * 1.05f,
                normalScale.z
            );

            if (JumpDust != null)
            {
                JumpDust.Play();
            }

            if (PlayerAudioSource != null && JumpSound != null)
            {
                PlayerAudioSource.PlayOneShot(JumpSound);
            }
        }

        SR.transform.localScale = Vector3.Lerp(
            SR.transform.localScale,
            normalScale,
            10f * Time.deltaTime
        );
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            moveX * currentSpeed,
            rb.linearVelocity.y
        );

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpsLeft = MaxJumpsLeft;
        }
    }

    private void Game_Over()
    {
        AreuDead = true;
        SceneManager.LoadScene("Game Over");
    }

    public void UpdateHealth()
    {
        if (HealthText != null)
        {
            HealthText.text = "Health: " + Health;
        }
    }
}