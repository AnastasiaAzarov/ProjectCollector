using UnityEngine;

public class YesManRunning : MonoBehaviour
{

    public float moveSpeed = 3f;

    public float groundY = -3.234f;

    public int damageAmount = 1;

    public float destroyX = -12f;

    private Rigidbody2D rb;

    private Transform player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
            
        }

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
        Vector2 movement = Vector2.left * moveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(rb.position + movement);

        if (Mathf.Abs(rb.position.y - groundY) > 0.001f)
        {
            rb.position = new Vector2(
                rb.position.x, groundY
            );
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

            //Debug.Log("Running enemy hit the player!");
        }
    }
}
