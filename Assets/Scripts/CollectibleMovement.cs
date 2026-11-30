using UnityEngine;

public class CollectibleMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    public float destroyX = -12f;

    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
        if (rb != null)
        {
            Vector2 movement = Vector2.left * moveSpeed * Time.fixedDeltaTime;

            rb.MovePosition(rb.position + movement);

            if (rb.position.x < destroyX)
            {
                Destroy(gameObject);
                
            }
        }
    }
}
