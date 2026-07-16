using UnityEngine;

public class RabbitColorLoader : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        Color savedColor = new Color(
            PlayerPrefs.GetFloat("RabbitColorR", 1f),
            PlayerPrefs.GetFloat("RabbitColorG", 1f),
            PlayerPrefs.GetFloat("RabbitColorB", 1f),
            1f
        );

        spriteRenderer.color = savedColor;
    }
}