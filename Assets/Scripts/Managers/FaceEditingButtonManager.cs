using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// This class mostly exists to let me access the OnSelect events of the buttons in the Face Selection Menu
/// In the past I was also messing with OnDeselect, but I found a much easier way to do what I want. 
/// </summary>
public class FaceEditingButtonManager : MonoBehaviour, ISelectHandler
{
    // deselect
    // select
    // click

    /// <summary>
    /// When this button is selected, assing it to FSMSelected in the GUIManager
    /// </summary>
    /// <param name="eventData">OnSelect's eventData</param>
    public void OnSelect(BaseEventData eventData)
    {
        GUIManager.Instance.FSMSelected = GetComponent<Button>();
    }
}
