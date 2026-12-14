using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public float MoveSpeed = 8f;
    public int Damage = 1;
    public float MoveSpeedIncreaseAmount = 1.5f;
    public float SpeedIncrease = 5f;
    public float speedtimer = 0f;

    [Header("Attack")]
    public float DamageCooldown = 1f;

    [HideInInspector]
    public EnemySpawner Spawner;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Playerscript player;

    private float nextDamageTime;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        player =
            FindFirstObjectByType<Playerscript>();

        if (player == null)
        {
            Debug.LogError(
                "No Playerscript found!"
            );
        }
    }

    private void FixedUpdate()
    {
        if (player == null)
            return;

        Vector2 direction =
            (
                player.transform.position -
                transform.position
            ).normalized;

        rb.linearVelocity =
            direction * MoveSpeed;

        if (sr != null)
        {
            sr.flipX =
                direction.x < 0;
        }
        speedtimer += Time.fixedDeltaTime;
        if (speedtimer >= SpeedIncrease)
        {
            MoveSpeed += MoveSpeedIncreaseAmount;
            speedtimer = 0f;
        }
    }

    private void OnCollisionStay2D(
        Collision2D collision)
    {
        Playerscript hitPlayer =
            collision.collider.GetComponent<Playerscript>();

        if (hitPlayer == null)
            return;

        if (Time.time < nextDamageTime)
            return;

        hitPlayer.TakeDamage(Damage);

        nextDamageTime =
            Time.time + DamageCooldown;
    }

    private void OnDestroy()
    {
        if (Spawner != null)
        {
            Spawner.EnemyDied();
        }
    }
}