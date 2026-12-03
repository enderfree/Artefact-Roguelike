using UnityEngine;

/// <summary>
/// The main menu manager handles the logic from the main menu
/// </summary>
public class MainMenuManager : MonoBehaviour
{
    /// <summary>
    /// When the start button is clicked, start the game
    /// </summary>
    public void StartClicked()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("SamScene");
    }

    /// <summary>
    /// todo
    /// </summary>
    public void SettingClicked()
    {
        // todo
    }

    /// <summary>
    /// When the quit button is clicked, close the game
    /// </summary>
    public void QuitClicked()
    {
        Application.Quit();
    }
}
