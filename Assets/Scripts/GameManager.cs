using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI carrotsText;

    public int carrots = 0;

    void Start()
    {
        UpdateCarrotsText();
    }

    public void AddCarrot()
    {
        carrots++;
        UpdateCarrotsText();
    }

    public bool UseCarrot()
    {
        if (carrots <= 0)
        {
            return false;
        }

        carrots--;
        UpdateCarrotsText();
        return true;
    }

    private void UpdateCarrotsText()
    {
        carrotsText.text = "CENOURAS: " + carrots;
    }
}