using UnityEngine;

public class GroundMovement : MonoBehaviour
{

    public float moveSpeed = 5f;

    private SpriteRenderer[] groundSegments;
    private Camera mainCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        groundSegments = GetComponentsInChildren<SpriteRenderer>(); 

        mainCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        foreach (SpriteRenderer ground in groundSegments)
        {
            ground.transform.position += Vector3.left * moveSpeed * Time.deltaTime;
        }

        SpriteRenderer leftmost = groundSegments[0];
        SpriteRenderer rightmost = groundSegments[0];

        foreach (SpriteRenderer ground in groundSegments)
        {
            if (ground.bounds.min.x < leftmost.bounds.min.x)
                leftmost = ground;

            if (ground.bounds.max.x > rightmost.bounds.max.x)
                rightmost = ground;
        }

        float cameraLeft = mainCamera.transform.position.x
            - mainCamera.orthographicSize * mainCamera.aspect;

        // Recycle the ground piece when it leaves the camera.
        if (leftmost.bounds.max.x < cameraLeft)
        {
            float distance = rightmost.bounds.max.x
                - leftmost.bounds.min.x;

            leftmost.transform.position +=
                Vector3.right * distance;
        }


    }
}
