using UnityEngine;

public class BushMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    public float destroyX = -12f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
            
        }
    }
}
