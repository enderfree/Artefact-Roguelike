using UnityEngine;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    // Fields
    [SerializeField] private TMP_Text _gameoverText;
    [SerializeField] private string _victoryMessage;
    [SerializeField] private string _defeatMessage;

    public static bool Won = false;

    // Monobehavior
    private void Awake()
    {
        Init();
    }

    // my functions
    private void Init()
    {
        if (Won)
        {
            _gameoverText.text = _victoryMessage;
        }
        else
        {
            _gameoverText.text = _defeatMessage;
        }

        Won = false;
    }

    public void MainMenuClicked()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
