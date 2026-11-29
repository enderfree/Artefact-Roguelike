using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    public void StartClicked()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("SamScene");
    }

    public void SettingClicked()
    {
        // todo
    }

    public void QuitClicked()
    {
        Application.Quit();
    }
}
