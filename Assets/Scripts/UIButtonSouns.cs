using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIButtonSounds : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    [SerializeField] private SfxId hoverSfx = SfxId.UiHover;
    [SerializeField] private SfxId clickSfx = SfxId.UiClick;

    private Button _button;
    private void Awake() => _button = GetComponent<Button>();

    public void OnPointerEnter(PointerEventData _)
    {
        if (_button != null && !_button.interactable) return;
        AudioManager.Play(hoverSfx, 0.6f);
    }

    public void OnPointerClick(PointerEventData _)
    {
        if (_button != null && !_button.interactable) return;
        AudioManager.Play(clickSfx);
    }
}