using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;
using TMPro;

/// <summary>
/// A menu to confirm your dice faces. 
/// </summary>
public class ConfirmationMenuManager : MonoBehaviour
{
    /// <summary>
    /// these should be the 6 buttons from this menu
    /// </summary>
    [SerializeField] private List<Button> _toConfirm;

    /// <summary>
    /// What to do of the player confirms
    /// </summary>
    private Action _onYes;

    /// <summary>
    /// What to do if the player declines
    /// </summary>
    private Action _onNo;

    // Functions

    /// <summary>
    /// Fill the menu and diplay it
    /// </summary>
    /// <param name="optionsToConfirm">always give 6</param>
    /// <param name="onYes">what happens OnAccept</param>
    /// <param name="onNo">what happens when people choose to go back</param>
    public void DisplaySelectionConfirmationMenu(List<string> optionsToConfirm, Action onYes, Action onNo)
    {
        for (int i = 0; i < 6; ++i)
        {
            _toConfirm[i].GetComponentInChildren<TMP_Text>().text = optionsToConfirm[i];
        }

        _onYes = onYes;
        _onNo = onNo;

        gameObject.SetActive(true);
    }

    /// <summary>
    /// Close this menu
    /// </summary>
    public void CloseSelectionConfirmationMenu()
    {
        gameObject.SetActive(false);
    }

    // Handle Buttons

    /// <summary>
    /// If people click yes, act accordingly
    /// </summary>
    public void OnYes()
    {
        _onYes();
    }

    /// <summary>
    /// If people click no, act accordingly
    /// </summary>
    public void OnNo()
    {
        _onNo();
    }
}
