using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

/// <summary>
/// A modulable Yes/No menu
/// </summary>
public class YesNoMenuManager : MonoBehaviour
{
    // Fields

    /// <summary>
    /// The question people will answer to
    /// </summary>
    [SerializeField] private TMP_Text _text;

    /// <summary>
    /// the yes button
    /// </summary>
    [SerializeField] private Button _yes;

    /// <summary>
    /// the no button
    /// </summary>
    [SerializeField] private Button _no;

    /// <summary>
    /// what happens on yes
    /// </summary>
    private Action _onYes;

    /// <summary>
    /// what happens on no
    /// </summary>
    private Action _onNo;

    // Functions

    /// <summary>
    /// Set values for this menu and then show it
    /// </summary>
    /// <param name="text">The question to answer</param>
    /// <param name="onYes">What happens when yes is clicked</param>
    /// <param name="onNo">What happens when no is clicked</param>
    /// <param name="yes">The yes button's label</param>
    /// <param name="no">The no button's label</param>
    public void DisplayYesNoMenu(string text, Action onYes, Action onNo, string yes = "Accept", string no = "Cancel")
    {
        _text.text = text;
        _yes.GetComponentInChildren<TMP_Text>().text = yes;
        _no.GetComponentInChildren<TMP_Text>().text = no;
        _onYes = onYes;
        _onNo = onNo;

        gameObject.SetActive(true);
    }

    /// <summary>
    /// Hide this menu
    /// </summary>
    public void CloseYesNoMenu()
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
