using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MoveButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image iconImage;

    private Move _move;
    private Button _button;

    private void Awake() => _button = GetComponent<Button>();

    public void Setup(Move move, Sprite icon)
    {
        _move = move;
        if (icon != null) iconImage.sprite = icon;
        _button.onClick.AddListener(OnClicked);
    }

    public void SetInteractable(bool value) => _button.interactable = value;

    private void OnClicked()
    {
        if (_move == null) return;
        FindObjectOfType<PlayerCombat>().UseMove(_move);
    }

    public void OnPointerEnter(PointerEventData _)
    {
        if (_move != null) BattleUI.Instance.ShowTooltip(_move);
    }

    public void OnPointerExit(PointerEventData _) => BattleUI.Instance.HideTooltip();
}
