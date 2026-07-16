using UnityEngine;
using UnityEngine.UI;

public class ScrollingBackground : MonoBehaviour
{
    public Vector2 scrollSpeed = new Vector2(-0.02f, 0.02f);
    public Vector2 tileSize = new Vector2(3f, 3f);

    private RawImage rawImage;

    void Start()
    {
        rawImage = GetComponent<RawImage>();

        rawImage.uvRect = new Rect(
            rawImage.uvRect.position,
            tileSize
        );
    }

    void Update()
    {
        Rect uv = rawImage.uvRect;

        uv.position += scrollSpeed * Time.deltaTime;

        rawImage.uvRect = uv;
    }
}