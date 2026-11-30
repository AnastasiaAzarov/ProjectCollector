using UnityEngine;

public class BusinessManEnemy : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform projectileSpawnPoint;

    public float moveSpeed = 3f;
    
    public float throwCooldown = 3f;

    public int damageAmount = 1;

    public float destroyX = -12f;

    private Animator animator;
    private Rigidbody2D rb;
    private float throwTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();

        rb = GetComponent<Rigidbody2D>();

        throwTimer = throwCooldown;

    }

    // Update is called once per frame
    void Update()
    {
        throwTimer -= Time.deltaTime;

        if(throwTimer <= 0f)
        {
            ThrowAnimation();
            throwTimer = throwCooldown;
        }
    }

    void FixedUpdate()
    {

        if (rb == null)
        {
            
            return;

        }

        Vector2 movement = Vector2.left * moveSpeed * Time.fixedDeltaTime;

        Vector2 newPosition = rb.position + movement;

        rb.MovePosition(newPosition);

        if(newPosition.x < destroyX)
        {
            Destroy(gameObject);
        }

    }

    void ThrowAnimation()
    {
        if(animator != null)
        {
            animator.SetTrigger("Throw");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damageAmount);

        }
    }

    public void ThrowProjectile()
    {
        if (projectilePrefab == null || projectileSpawnPoint == null)
        {
            return;
        }

        GameObject projectile = Instantiate(projectilePrefab, projectileSpawnPoint.position, Quaternion.identity);

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if(player != null)
        {

            Vector2 direction = Vector2.left;

            LicenseProjectile licenseProjectile = projectile.GetComponent<LicenseProjectile>();

            if (licenseProjectile != null)
            {
                Debug.Log("LiceneseProjectile component found!");

                licenseProjectile.Launch(direction);
            }

        }


    }
  

}
