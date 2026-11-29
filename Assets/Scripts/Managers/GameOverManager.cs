using UnityEngine;

public class GameOverManager : MonoBehaviour
{
    public void MainMenuClicked()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
