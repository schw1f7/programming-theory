using TMPro;
using UnityEngine;

/// <summary>
/// Base shape class
/// </summary>
public class Shape : MonoBehaviour
{
    public TextMeshProUGUI shapeText;

    private Color color;

    private int sides;
    public int sideCount
    {
        get => sides;
        set
        {
            if (value < 2 || value > 10)
            {
                // Handle error
            } else
            {
                sides = value;
            }
        }
    }

    public void DisplayText()
    {
        shapeText.text = $"This shape has {sides} sides and is {color}";
    }
}
