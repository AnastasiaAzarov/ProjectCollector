using UnityEngine;

public class SkyMovement : MonoBehaviour
{
    public float moveSpeed = 1.5f;
    private SpriteRenderer skyRenderer;
    private float titleWidth;
    private float startingPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        skyRenderer = GetComponent<SpriteRenderer>();

        titleWidth = skyRenderer.sprite.rect.width / skyRenderer.sprite.pixelsPerUnit;

        startingPosition = transform.position.x;

    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        while (transform.position.x <= startingPosition - titleWidth)
        {
            transform.position += Vector3.right * titleWidth;
        }
    }
}
