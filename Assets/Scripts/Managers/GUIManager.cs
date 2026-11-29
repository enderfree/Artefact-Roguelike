using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.UI;

public class GUIManager : MonoBehaviour
{
    //// Fields
    [Header("Outside Scripts")]
    [SerializeField] private Player _playerStats;
    [SerializeField] private YesNoMenuManager _yesNoMenuManager;
    [SerializeField] private ConfirmationMenuManager _confirmationSelectionMenuManager;

    [Header("Hud Sections")]
    // the yes/no panel is not a child of the menu panel
    [SerializeField] private GameObject _menuPanel;
    [SerializeField] private GameObject _faceSelectionMenu;

    [Header("Hud Ojects")]
    [SerializeField] private Slider _hpBar;
    // Should always be 6
    [SerializeField] private List<Button> _fsmLoadoutButtons;
    // Should always be 6
    [SerializeField] private List<Button> _fsmOptionButtons;

    // Non-Serialized
    private static GUIManager _instance;
    private const string _emptyOption = "---";

    private Button _fsmSelected;
    private List<BlessingEffect> _fsmOptions;
    private List<List<BlessingEffect>> _fsmTempSelections;

    //// MonoBehavior
    private void OnEnable()
    {
        CreateSingleton();

        Player.OnHPChanged += OnHPChanged;
        Player.OnMaxHPChanged += OnMaxHPChanged;
    }

    private void OnDisable()
    {
        DestroySingleton();

        Player.OnHPChanged -= OnHPChanged;
        Player.OnMaxHPChanged -= OnMaxHPChanged;
    }

    //// My Functions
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

    private void DestroySingleton()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    // Face Selection Menu
    /// <summary>
    /// Initialize this menu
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

    private void SwapLoadoutOption(int loadout, int option)
    {
        _fsmSelected = null;
        _fsmTempSelections[loadout].Add(_fsmOptions[option]);

        Debug.Log("Loadout i: " + loadout + " Option i: " + option);
    }

    // Face Selection Menu Buttons (this does not include those in a list as those do weird things)
    public void ResetButton()
    {
        _yesNoMenuManager.DisplayYesNoMenu("Are you sure you want to discard your pending changes?", () => {
            // onAccept
            _fsmTempSelections = Player.GetEmptyBlessingList();
            _yesNoMenuManager.CloseYesNoMenu();
            // onCancel
        }, () => _yesNoMenuManager.CloseYesNoMenu());
    }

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
    private void OnHPChanged(float newHP)
    {
        _hpBar.value = newHP;
    }

    private void OnMaxHPChanged(float newMaxHP)
    {
        // og scale is 1, so we need a percentage on that scale
        float percentIncrease = (newMaxHP - _playerStats.DefaultMaxHP)/100f;

        _hpBar.maxValue = newMaxHP;
        _hpBar.transform.localScale += new Vector3(percentIncrease, percentIncrease, percentIncrease);
    }

    //// Getters and Setters
    public static GUIManager Instance
    {
        get
        {
            return _instance;
        }
    }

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
