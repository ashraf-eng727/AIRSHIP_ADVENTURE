using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroManager : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("Play");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
