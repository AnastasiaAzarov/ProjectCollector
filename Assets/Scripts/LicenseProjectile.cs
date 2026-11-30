using UnityEngine;

public class LicenseProjectile : MonoBehaviour
{

    public float moveSpeed = 5f;

    public int damageAmount = 1;

    public float destroyX = -12f;

    private Rigidbody2D rb;
    private Vector2 moveDirection;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 direction)
    {
        moveDirection = direction.normalized;

        //Debug.Log("Projectile launch direction: " + moveDirection);
    }

    // Update is called once per frame
    void Update()
    {
        if (moveDirection != Vector2.zero)
        {
            Vector2 movement = moveDirection * moveSpeed * Time.fixedDeltaTime;

            rb.MovePosition(rb.position + movement);

        }

        if (rb.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damageAmount);

            //Debug.Log("Game License Paper hit the Player!");

            Destroy(gameObject);
        }
    }
}
