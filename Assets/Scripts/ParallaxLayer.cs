using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    public float parallaxSpeed = 0.2f;
    public bool fitCameraHeight = true;

    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;
    private float spriteWidth;
    private Vector3 previousCameraPosition;

    void Start()
    {
        mainCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();

        previousCameraPosition = mainCamera.transform.position;

        if (fitCameraHeight)
        {
            FitToCameraHeight();
        }

        spriteWidth = spriteRenderer.sprite.bounds.size.x * transform.localScale.x;

        CreateSideCopy("Left Copy", -1);
        CreateSideCopy("Right Copy", 1);
    }

    void LateUpdate()
    {
        Vector3 cameraDelta = mainCamera.transform.position - previousCameraPosition;

        transform.position = new Vector3(
            transform.position.x - cameraDelta.x * parallaxSpeed,
            mainCamera.transform.position.y,
            transform.position.z
        );
        
        previousCameraPosition = mainCamera.transform.position;

        RepeatHorizontally();
    }

    private void FitToCameraHeight()
    {
        float cameraHeight = mainCamera.orthographicSize * 2f;
        float spriteHeight = spriteRenderer.sprite.bounds.size.y;

        float newScale = cameraHeight / spriteHeight;

        transform.localScale = new Vector3(
            newScale,
            newScale,
            1f
        );
    }

    private void CreateSideCopy(string objectName, int direction)
    {
        GameObject copy = new GameObject(objectName);

        copy.transform.SetParent(transform);
        copy.transform.localPosition = new Vector3(
            spriteRenderer.sprite.bounds.size.x * direction,
            0f,
            0f
        );

        copy.transform.localRotation = Quaternion.identity;
        copy.transform.localScale = Vector3.one;

        SpriteRenderer copyRenderer = copy.AddComponent<SpriteRenderer>();

        copyRenderer.sprite = spriteRenderer.sprite;
        copyRenderer.sortingLayerID = spriteRenderer.sortingLayerID;
        copyRenderer.sortingOrder = spriteRenderer.sortingOrder;
    }

    private void RepeatHorizontally()
    {
        float distanceFromCamera = mainCamera.transform.position.x - transform.position.x;

        if (distanceFromCamera > spriteWidth)
        {
            transform.position += Vector3.right * spriteWidth;
        }
        else if (distanceFromCamera < -spriteWidth)
        {
            transform.position += Vector3.left * spriteWidth;
        }
    }

}
