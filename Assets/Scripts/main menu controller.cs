using UnityEngine;
using UnityEngine.SceneManagement;

public class controller : MonoBehaviour
{
    // function for play button
    public void PlayGame()
    {
        SceneManager.LoadScene("official");
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
