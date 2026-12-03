using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Enemy;

/// <summary>
/// This manage manages the in game graphical interface
/// </summary>
public class GUIManager : MonoBehaviour
{
    //// Fields

    /// <summary>
    /// A reference to the player
    /// </summary>
    
    // the XML comment must be above the header to work for some reasons
    [Header("Outside Scripts")]
    [SerializeField] private Player _playerStats;

    /// <summary>
    /// A reference to the YesNoMenuManager. 
    /// Lets you make Yes/No popups. 
    /// </summary>
    [SerializeField] private YesNoMenuManager _yesNoMenuManager;

    /// <summary>
    /// A reference to the ConfirmationMenuManager. 
    /// Allows to make a popup to confirm dice faces/loadout. 
    /// </summary>
    [SerializeField] private ConfirmationMenuManager _confirmationSelectionMenuManager;

    /// <summary>
    /// The menu panel is a panel at the center of the game screen. 
    /// </summary>
    [Header("Hud Sections")]
    // the yes/no panel is not a child of the menu panel
    [SerializeField] private GameObject _menuPanel;

    /// <summary>
    /// The panel containing the menu that allows editing dice faces
    /// </summary>
    [SerializeField] private GameObject _faceSelectionMenu;

    /// <summary>
    /// The player's HP bar
    /// </summary>
    [Header("Hud Ojects")]
    [SerializeField] private Slider _hpBar;

    /// <summary>
    /// A list of the buttons containing your loadout in the Face Selection Menu
    /// </summary>
    // Should always be 6
    [SerializeField] private List<Button> _fsmLoadoutButtons;

    /// <summary>
    /// A list of the buttons containing your available options in the Face Selection Menu
    /// </summary>
    // Should always be 6
    [SerializeField] private List<Button> _fsmOptionButtons;

    // Non-Serialized

    /// <summary>
    /// GUIManager is a singleton
    /// </summary>
    private static GUIManager _instance;

    /// <summary>
    /// The text to be displayed if an option is null
    /// </summary>
    private const string _emptyOption = "---";

    /// <summary>
    /// The currently selected Face Selection Menu button
    /// </summary>
    private Button _fsmSelected;

    /// <summary>
    /// The list of BlessingEffects to suggest to the player in the Face Selection Menu
    /// </summary>
    private List<BlessingEffect> _fsmOptions;

    /// <summary>
    /// The pending selection in the Face Selection Menu
    /// </summary>
    private List<List<BlessingEffect>> _fsmTempSelections;

    //// MonoBehavior

    /// <summary>
    /// Create Singleton and Subscribe to events on Enable
    /// </summary>
    private void OnEnable()
    {
        CreateSingleton();
        SubscribeToEvents();
    }

    /// <summary>
    /// Unsubscribe to events and Destroy Singleton on Disable
    /// </summary>
    private void OnDisable()
    {
        DestroySingleton();
        UnsubscribeFromEvents();
    }

    //// My Functions
    
    /// <summary>
    /// Set things to their default state (set defaults and hide some menues)
    /// </summary>
    public void Init()
    {
        _fsmTempSelections = Player.GetEmptyBlessingList();
        FillFaceSelectionMenuLoadout();
        FillFaceSelectionMenuOptions(new List<BlessingEffect>());
        _faceSelectionMenu.SetActive(false);
        _menuPanel.SetActive(false);
        _yesNoMenuManager.CloseYesNoMenu();
        _confirmationSelectionMenuManager.CloseSelectionConfirmationMenu();
        
        _hpBar.maxValue = _playerStats.MaxHP;
        _hpBar.value = _playerStats.HP; 
    }

    /// <summary>
    /// Create the singleton instance and prevent the creation of other ones. 
    /// </summary>
    private void CreateSingleton()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Flush the current singleton instance.
    /// </summary>
    private void DestroySingleton()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    /// <summary>
    /// Listen to the Player's HP and MaxHP changes to ajust the HP bar in consequence
    /// </summary>
    private void SubscribeToEvents()
    {
        Player.OnHPChanged += OnHPChanged;
        Player.OnMaxHPChanged += OnMaxHPChanged;
    }

    /// <summary>
    /// Unsubscribe as to not make duplicate events when the object is reenabled. 
    /// </summary>
    private void UnsubscribeFromEvents()
    {
        Player.OnHPChanged -= OnHPChanged;
        Player.OnMaxHPChanged -= OnMaxHPChanged;
    }

    // Face Selection Menu

    /// <summary>
    /// Set _fsmTempSelections to an empty list as no selections were made before the menu was opened. 
    /// Fill the loadout and options to be displayed. 
    /// Then display the Face Selection Menu. 
    /// </summary>
    /// <param name="options">The options offered to the player</param>
    private void OpenFaceSelectionMenu(List<BlessingEffect> options)
    {
        _fsmTempSelections = Player.GetEmptyBlessingList();
        FillFaceSelectionMenuLoadout();
        FillFaceSelectionMenuOptions(options);
        
        _menuPanel.SetActive(true);
        _faceSelectionMenu.SetActive(true);
    }

    /// <summary>
    /// Fill the loadout section of the face selection menu based on the player's current loadout
    /// </summary>
    private void FillFaceSelectionMenuLoadout()
    {
        for (int i = 0; i < 6; ++i)
        {
            string btnText = (i + 1) + ". " + _playerStats.Loadout[i].Name.ToString();
            List<BlessingEffect> iterrationList = new List<BlessingEffect>(_playerStats.BlessingEffects[i]);
            iterrationList.AddRange(_fsmTempSelections[i]);

            foreach (BlessingEffect effect in iterrationList)
            {
                btnText += "\n" + effect.Name.ToString() + " (" + effect.Description + ")";
            }

            _fsmLoadoutButtons[i].GetComponentInChildren<TMP_Text>().text = btnText;
        }
    }

    /// <summary>
    /// Fills the options the player can select from the option table in the face selection menu
    /// </summary>
    /// <param name="options">A list containing a maximum of 6 options</param>
    private void FillFaceSelectionMenuOptions(List<BlessingEffect> options)
    {
        // 6 is hardcoded at a few places because we based even the design on a d6 and while I could link
        // to a dice size variable or something else, we'd still need to redesign pretty much every thing, 
        // so it's not worth the hassle
        if (options.Count < 6)
        {
            options.AddRange(Enumerable.Repeat<BlessingEffect>(null, 6 - options.Count));
        }

        _fsmOptions = options;

        for (int i = 0; i < 6; ++i)
        {
            if (options[i] != null)
            {
                _fsmOptionButtons[i].GetComponentInChildren<TMP_Text>().text = options[i].Name.ToString() + "/n" + options[i].Description;
            }
            else
            {
                _fsmOptionButtons[i].GetComponentInChildren<TMP_Text>().text = _emptyOption;
            }
        }
    }

    /// <summary>
    /// Swap a dice face with a selected option in the Face Selection Menu
    /// </summary>
    /// <param name="loadout">id of the face of the loadout you wanna swal</param>
    /// <param name="option">id of the selected option</param>
    private void SwapLoadoutOption(int loadout, int option)
    {
        _fsmSelected = null;
        _fsmTempSelections[loadout].Add(_fsmOptions[option]);

        Debug.Log("Loadout i: " + loadout + " Option i: " + option);
    }

    // Face Selection Menu Buttons (this does not include those in a list as those do weird things)

    /// <summary>
    /// When the reset button is pressed, pop a Yes/No menu asking the player 
    /// if they want to discard their choices. If the player then clicks on Accept, 
    /// reset _fsmTempSelections and close this popup menu. If they instead press on 
    /// Cancel, just close the popup menu. 
    /// </summary>
    public void ResetButton()
    {
        _yesNoMenuManager.DisplayYesNoMenu("Are you sure you want to discard your pending changes?", () => {
            // onAccept
            _fsmTempSelections = Player.GetEmptyBlessingList();
            _yesNoMenuManager.CloseYesNoMenu();
            // onCancel
        }, () => _yesNoMenuManager.CloseYesNoMenu());
    }

    /// <summary>
    /// When the accept button is pressed, pop a menu that shows the selected options and allow to accept 
    /// or deny them. If you denie, this popup will simply close, but if you accept, the selections will 
    /// be applied to the loadout and the entire face selection menu will close, sending you back to gameplay
    /// </summary>
    public void AcceptButton()
    {
        List<string> confirmationOptionText = new List<string>();

        for (int i = 0; i < 6; ++i)
        {
            string text = (i + 1) + ". ";

            if (_fsmTempSelections[i].Count == 0)
            {
                text += "no change";
            }
            else
            {
                text += "+";

                for (int j = 0; j < _fsmTempSelections[i].Count; ++j)
                {
                    text += _fsmTempSelections[i][j].Name.ToString();

                    if (j == _fsmTempSelections[i].Count - 2)
                    {
                        text += " and ";
                    }
                    else if (j == _fsmTempSelections[i].Count - 1)
                    {
                        // don't add anything after the last one
                    }
                    else
                    {
                        text += ", ";
                    }
                }
            }

            confirmationOptionText.Add(text);
        }

        _confirmationSelectionMenuManager.DisplaySelectionConfirmationMenu(confirmationOptionText,() => {
            // OnYes
            for (int i = 0; i < 6; ++i)
            {
                foreach (BlessingEffect effect in _fsmTempSelections[i])
                {
                    _playerStats.BlessingEffects[i].Add(effect);
                }
            }

            _confirmationSelectionMenuManager.CloseSelectionConfirmationMenu();
            _faceSelectionMenu.SetActive(false);
            _menuPanel.SetActive(false);
            // OnNo
        }, () => _confirmationSelectionMenuManager.CloseSelectionConfirmationMenu());
    }

    //// Events
    
    /// <summary>
    /// When the player's HP changed, adjust the slider to show
    /// </summary>
    /// <param name="newHP">the new value of the player's hp</param>
    private void OnHPChanged(float newHP)
    {
        _hpBar.value = newHP;
    }

    /// <summary>
    /// When the player's Max HP changes, make the HP Bar smaller or bigger
    /// </summary>
    /// <param name="newMaxHP">the new value of the player's max hp</param>
    private void OnMaxHPChanged(float newMaxHP)
    {
        // og scale is 1, so we need a percentage on that scale
        float percentIncrease = (newMaxHP - _playerStats.DefaultMaxHP)/100f;

        _hpBar.maxValue = newMaxHP;
        _hpBar.transform.localScale += new Vector3(percentIncrease, percentIncrease, percentIncrease);
    }

    //// Getters and Setters

    /// <summary>
    /// Singleton instance accessor
    /// </summary>
    public static GUIManager Instance
    {
        get
        {
            return _instance;
        }
    }

    /// <summary>
    /// returns the currently selected Face Selection Menu loadout or option button
    /// When set, if the previous value was loadout and the new one is option and vice versa, 
    /// swap
    /// </summary>
    public Button FSMSelected
    {
        get
        {
            return _fsmSelected;
        }
        set
        {
            Button newValue = value;

            if (_fsmSelected != null)
            {
                if (_fsmLoadoutButtons.Contains(_fsmSelected) && _fsmOptionButtons.Contains(newValue))
                {
                    SwapLoadoutOption(_fsmLoadoutButtons.IndexOf(_fsmSelected), _fsmOptionButtons.IndexOf(newValue));
                    return;
                }
                else if (_fsmLoadoutButtons.Contains(newValue) && _fsmOptionButtons.Contains(_fsmSelected))
                {
                    SwapLoadoutOption(_fsmLoadoutButtons.IndexOf(newValue), _fsmOptionButtons.IndexOf(_fsmSelected));
                    return;
                }
            }

            _fsmSelected = newValue;
        }
    }
}
