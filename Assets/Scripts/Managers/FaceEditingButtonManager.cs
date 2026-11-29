using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FaceEditingButtonManager : MonoBehaviour, ISelectHandler
{
    // deselect
    // select
    // click

    public void OnSelect(BaseEventData eventData)
    {
        GUIManager.Instance.FSMSelected = GetComponent<Button>();
    }
}
