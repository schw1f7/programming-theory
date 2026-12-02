using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void ClickStart()
    {
        SceneManager.LoadScene(1);
    }
}
