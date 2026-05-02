using UnityEngine;
using UnityEngine.EventSystems;

public class MoveTooltipHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private string _moveName;

    public void SetMove(string moveName) => _moveName = moveName;

    public void OnPointerEnter(PointerEventData _)
    {
        if (string.IsNullOrEmpty(_moveName)) return;
        if (DragState.IsDragging) return;
        var move = MoveFactory.Create(_moveName);
        if (move != null) TooltipUI.Show(move);
    }

    public void OnPointerExit(PointerEventData _) => TooltipUI.Hide();
}