using TMPro;
using UnityEngine;

public class MainController : MonoBehaviour
{
    public Animal[] animals;

    public TextMeshProUGUI displayText;

    [SerializeField]
    private int index;

    private Animal currentAnimal;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        index = 0;
        ShowCurrent();
    }

    public void ClickNext()
    {
        index = (index + 1) % animals.Length; 
        ShowCurrent();
    }

    public void ClickPrevious()
    {
        index = (index - 1 + animals.Length) % animals.Length;
        ShowCurrent();
    }

    private void ShowCurrent()
    {
        if (currentAnimal != null) Destroy(currentAnimal.gameObject);

        currentAnimal = Instantiate(animals[index], transform);
        displayText.text = currentAnimal.GetDisplayText();
    }
}
