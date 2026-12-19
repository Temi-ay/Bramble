using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] float moveSpeed = 2f;
    [SerializeField] int maxHealth = 3;
    [SerializeField] int contactDamage = 1;
    [SerializeField] float damageCooldown = 1f;

    int health;
    float nextDamageTime;
    Rigidbody2D rb;
    SpriteRenderer sr;
    Transform player;

    void Awake()
    {
        // Awake: set up our own components and values
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        health = maxHealth;
    }

    void Start()
    {
        // Start: runs after every Awake, so the Player is guaranteed to exist
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null) player = playerObject.transform;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;

        if (direction.x != 0) sr.flipX = direction.x < 0;
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0) Destroy(gameObject);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (Time.time < nextDamageTime) return;

        if (collision.collider.TryGetComponent(out PlayerHealth playerHealth))
        {
            playerHealth.TakeDamage(contactDamage);
            nextDamageTime = Time.time + damageCooldown;
        }
    }
}