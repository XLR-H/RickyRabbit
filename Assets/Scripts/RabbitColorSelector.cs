using UnityEngine;
using UnityEngine.UI;

public class RabbitColorSelector : MonoBehaviour
{
    public Image rabbitPreview;

    public void SetBlack()
    {
        SetColor(new Color32(60, 60, 60, 255));
    }

    public void SetGray()
    {
        SetColor(new Color32(128, 128, 128, 255));
    }

    public void SetWhite()
    {
        SetColor(new Color32(240, 240, 240, 255));
    }

    public void SetBeige()
    {
        SetColor(new Color32(210, 180, 140, 255));
    }

    public void SetBrown()
    {
        SetColor(new Color32(120, 70, 35, 255));
    }

    public void SetRed()
    {
        SetColor(new Color32(200, 45, 45, 255));
    }

    public void SetOrange()
    {
        SetColor(new Color32(230, 120, 30, 255));
    }

    public void SetYellow()
    {
        SetColor(new Color32(235, 210, 45, 255));
    }

    public void SetGreen()
    {
        SetColor(new Color32(55, 170, 70, 255));
    }

    public void SetCyan()
    {
        SetColor(new Color32(40, 190, 200, 255));
    }

    public void SetBlue()
    {
        SetColor(new Color32(50, 90, 210, 255));
    }

    public void SetPurple()
    {
        SetColor(new Color32(130, 65, 180, 255));
    }

    public void SetPink()
    {
        SetColor(new Color32(220, 90, 150, 255));
    }

    private void SetColor(Color color)
    {
        rabbitPreview.color = color;
        
        PlayerPrefs.SetFloat("RabbitColorR", color.r);
        PlayerPrefs.SetFloat("RabbitColorG", color.g);
        PlayerPrefs.SetFloat("RabbitColorB", color.b);

        PlayerPrefs.Save();
    }
}