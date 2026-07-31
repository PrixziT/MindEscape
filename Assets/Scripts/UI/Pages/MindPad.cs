using UnityEngine;
using UnityEngine.UI;

public class MindPad : MonoBehaviour
{
    [SerializeField] private Toggle _iloToggle;
    [SerializeField] private Toggle _instructionsToggle;
    [SerializeField] private Toggle _toDoListToggle;
    [SerializeField] private Toggle _itemsToggle;

    public void SwitchToIloTab()
    {
        _iloToggle.isOn = true;
    }

    public void SwitchToInstructionsTab()
    {
        _instructionsToggle.isOn = true;
    }

    public void SwitchToToDoListTab()
    {
        _toDoListToggle.isOn = true;
    }

    public void SwitchToItemsTab()
    {
        _itemsToggle.isOn = true;
    }
}
