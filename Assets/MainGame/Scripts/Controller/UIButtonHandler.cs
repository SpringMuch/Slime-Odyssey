using UnityEngine;
using UnityEngine.SceneManagement;

public class UIButtonHandler : MonoBehaviour
{
    void Update()
    {
        if (SceneManager.GetActiveScene().name == "Credit" && Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("MenuGameplay");
        }
    }
    public void LoadGame()
    {
        SceneManager.LoadScene("GameLevel1");
    }
    public void LoadCredits()
    {
        SceneManager.LoadScene("Credit");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}

