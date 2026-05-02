using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableMoveTile : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameLabel;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private GameObject equippedOverlay;
    [SerializeField] private RectTransform dragGhostPrefab;

    public string MoveName { get; private set; }
    public MoveType MoveType { get; private set; }

    private RectTransform _ghost;
    private Canvas _canvas;
    private Vector3 _baseScale;
    private CharacterMenu _menu;

    public void Setup(string moveName, Sprite icon, CharacterMenu menu)
    {
        MoveName = moveName;
        MoveType = MoveRegistry.GetMoveType(moveName);
        _menu = menu;
        _baseScale = transform.localScale;

        if (nameLabel != null) nameLabel.text = moveName;
        if (iconImage != null && icon != null) iconImage.sprite = icon;

        _canvas = GetComponentInParent<Canvas>();

        var hover = GetComponent<MoveTooltipHover>();
        if (hover != null) hover.SetMove(moveName);

        DragState.OnDragStart += OnAnyDragStart;
        DragState.OnDragEnd += OnAnyDragEnd;
        RefreshEquippedState();
    }

    private void OnDestroy()
    {
        DragState.OnDragStart -= OnAnyDragStart;
        DragState.OnDragEnd -= OnAnyDragEnd;
    }

    public void RefreshEquippedState()
    {
        if (equippedOverlay != null)
            equippedOverlay.SetActive(PlayerLoadout.IsEquipped(MoveName));
    }

    public void OnBeginDrag(PointerEventData e)
    {
        DragState.Begin(MoveName, MoveType);
        AudioManager.Play(SfxId.UiDragPickup);

        _ghost = Instantiate(dragGhostPrefab, _canvas.transform);
        _ghost.GetComponent<Image>().sprite = iconImage.sprite;
        _ghost.GetComponent<CanvasGroup>().blocksRaycasts = false;
        UpdateGhost(e);
    }

    public void OnDrag(PointerEventData e) => UpdateGhost(e);

    public void OnEndDrag(PointerEventData e)
    {
        if (_ghost != null) Destroy(_ghost.gameObject);
        DragState.End();
        _menu?.RefreshAllTiles();
    }

    private void UpdateGhost(PointerEventData e)
    {
        if (_ghost == null) return;
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            (RectTransform)_canvas.transform, e.position, e.pressEventCamera, out Vector3 world);
        _ghost.position = world;
    }

    private void OnAnyDragStart()
    {
        if (DragState.MoveName == MoveName) return;
        canvasGroup.alpha = 0.45f;
        transform.localScale = _baseScale * 0.9f;
        canvasGroup.blocksRaycasts = false;
    }

    private void OnAnyDragEnd()
    {
        canvasGroup.alpha = 1f;
        transform.localScale = _baseScale;
        canvasGroup.blocksRaycasts = true;
    }

    public void OnPointerEnter(PointerEventData _) { }
    public void OnPointerExit(PointerEventData _) { }
}