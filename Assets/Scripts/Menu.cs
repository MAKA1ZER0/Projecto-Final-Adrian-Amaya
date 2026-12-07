using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] private GameObject PauseLabel;
    public void OnStartButton()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Game");
    }

    public void OnReturnButton()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Menu");
    }


    public void OnQuitButton()
    {
        Debug.Log("Quit");
        Application.Quit();
    }

    public void OnUnpauseButton()
    {
        Time.timeScale = 1;
        PauseLabel.SetActive(false);
    }
}
