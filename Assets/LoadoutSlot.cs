using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LoadoutSlot : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameLabel;
    [SerializeField] private GameObject emptyPlaceholder;
    [SerializeField] private RectTransform contentRoot; // inner wrapper that gets animated

    private int _slotIndex;
    private MoveIconMap _iconMap;
    private CharacterMenu _menu;

    private Coroutine _shakeRoutine;
    private Coroutine _hoverRoutine;
    private Coroutine _pulseRoutine;
    private bool _isHovered;

    public string MoveName { get; private set; }
    public MoveType SlotType { get; private set; }

    private RectTransform Anim => contentRoot != null ? contentRoot : (RectTransform)transform;

    public void Setup(int index, MoveType type, MoveIconMap iconMap, CharacterMenu menu)
    {
        _slotIndex = index;
        SlotType = type;
        _iconMap = iconMap;
        _menu = menu;

        DragState.OnDragStart += OnAnyDragStart;
        DragState.OnDragEnd += OnAnyDragEnd;

        Refresh();
    }

    private void OnDestroy()
    {
        DragState.OnDragStart -= OnAnyDragStart;
        DragState.OnDragEnd -= OnAnyDragEnd;
    }

    public void Refresh()
    {
        MoveName = PlayerLoadout.Get(_slotIndex);
        bool empty = string.IsNullOrEmpty(MoveName);
        if (emptyPlaceholder != null) emptyPlaceholder.SetActive(empty);
        if (iconImage != null)
        {
            iconImage.enabled = !empty;
            iconImage.sprite = empty ? null : _iconMap?.GetIcon(MoveName);
        }
        if (nameLabel != null) nameLabel.text = empty ? "" : MoveName;

        var hover = GetComponent<MoveTooltipHover>();
        if (hover != null) hover.SetMove(empty ? null : MoveName);
    }

    public void OnDrop(PointerEventData e)
    {
        if (!DragState.IsDragging) return;
        if (DragState.MoveType != SlotType) return;

        PlayerLoadout.Swap(_slotIndex, DragState.MoveName);
        AudioManager.Play(SfxId.UiDragDrop);
        Refresh();
        StartLandPulse();
        _menu?.RefreshAllSlots();
        _menu?.RefreshAllTiles();
        SaveSystem.Save();
    }

    public void OnPointerEnter(PointerEventData _)
    {
        _isHovered = true;
        if (DragState.IsDragging && DragState.MoveType == SlotType && !string.IsNullOrEmpty(MoveName))
            BeginHoverGrow();
    }

    public void OnPointerExit(PointerEventData _)
    {
        _isHovered = false;
        if (DragState.IsDragging) EndHoverGrow();
    }

    private void OnAnyDragStart()
    {
        if (DragState.MoveType == SlotType)
        {
            if (_shakeRoutine != null) StopCoroutine(_shakeRoutine);
            _shakeRoutine = StartCoroutine(Shake());
        }
    }

    private void OnAnyDragEnd()
    {
        if (_shakeRoutine != null) { StopCoroutine(_shakeRoutine); _shakeRoutine = null; }
        if (_hoverRoutine != null) { StopCoroutine(_hoverRoutine); _hoverRoutine = null; }

        if (_pulseRoutine == null)
            ResetAnim();
    }

    private void ResetAnim()
    {
        Anim.localScale = Vector3.one;
        Anim.localRotation = Quaternion.identity;
    }

    private IEnumerator Shake()
    {
        while (true)
        {
            if (_isHovered) { yield return null; continue; }
            float angle = (Mathf.PerlinNoise(Time.unscaledTime * 14f, 0f) - 0.5f) * 12f;
            float scale = 1f + (Mathf.PerlinNoise(0f, Time.unscaledTime * 10f) - 0.5f) * 0.08f;
            Anim.localRotation = Quaternion.Euler(0f, 0f, angle);
            Anim.localScale = Vector3.one * scale;
            yield return null;
        }
    }

    private void BeginHoverGrow()
    {
        if (_hoverRoutine != null) StopCoroutine(_hoverRoutine);
        Anim.localRotation = Quaternion.identity;
        _hoverRoutine = StartCoroutine(ScaleTo(Vector3.one * 1.18f));
    }

    private void EndHoverGrow()
    {
        if (_hoverRoutine != null) StopCoroutine(_hoverRoutine);
        _hoverRoutine = StartCoroutine(ScaleTo(Vector3.one));
    }

    private IEnumerator ScaleTo(Vector3 target)
    {
        Vector3 start = Anim.localScale;
        for (float t = 0f; t < 0.15f; t += Time.unscaledDeltaTime)
        {
            Anim.localScale = Vector3.Lerp(start, target, t / 0.15f);
            yield return null;
        }
        Anim.localScale = target;
    }

    private void StartLandPulse()
    {
        if (_pulseRoutine != null) StopCoroutine(_pulseRoutine);
        _pulseRoutine = StartCoroutine(LandPulse());
    }

    private IEnumerator LandPulse()
    {
        Anim.localRotation = Quaternion.identity;
        for (float t = 0f; t < 0.25f; t += Time.unscaledDeltaTime)
        {
            float pct = t / 0.25f;
            float s = pct < 0.5f
                ? Mathf.Lerp(1f, 1.25f, pct / 0.5f)
                : Mathf.Lerp(1.25f, 1f, (pct - 0.5f) / 0.5f);
            Anim.localScale = Vector3.one * s;
            yield return null;
        }
        ResetAnim();
        _pulseRoutine = null;
    }
}