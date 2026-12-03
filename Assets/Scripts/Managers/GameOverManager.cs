using UnityEngine;
using TMPro;

/// <summary>
/// Manages the GameOver screen
/// </summary>
public class GameOverManager : MonoBehaviour
{
    // Fields

    /// <summary>
    /// The element in which the victory or defeat message will be displayed
    /// </summary>
    [SerializeField] private TMP_Text _gameoverText;

    /// <summary>
    /// the message to be displayed upon victory
    /// </summary>
    [SerializeField] private string _victoryMessage;

    /// <summary>
    /// the message to be displayed upon defeat
    /// </summary>
    [SerializeField] private string _defeatMessage;

    /// <summary>
    /// if the player won or not
    /// </summary>
    public static bool Won = false;

    // Monobehavior

    /// <summary>
    /// Init on Awake
    /// </summary>
    private void Awake()
    {
        Init();
    }

    // my functions

    /// <summary>
    /// Assing the appropriate text in _gameoverText on Innit
    /// The game over screen has its own scene, so if the player won or not 
    /// is known before the scene change. 
    /// 
    /// Once the text is assigned, set Won to false as winning one game does not mean you will win the next 
    /// This lets us call Won only here and in case of victory. 
    /// </summary>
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

    /// <summary>
    /// If the Main Menu button is clicked, load the main menu scene
    /// </summary>
    public void MainMenuClicked()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
