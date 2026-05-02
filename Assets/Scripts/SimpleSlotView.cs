using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SimpleSlotView : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameLabel;

    public void Set(string moveName, Sprite icon)
    {
        bool empty = string.IsNullOrEmpty(moveName);
        if (iconImage != null)
        {
            iconImage.enabled = !empty && icon != null;
            if (icon != null) iconImage.sprite = icon;
        }
        if (nameLabel != null) nameLabel.text = empty ? "—" : moveName;

        var hover = GetComponent<MoveTooltipHover>();
        if (hover != null) hover.SetMove(empty ? null : moveName);
    }
}