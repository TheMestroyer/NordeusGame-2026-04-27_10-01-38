using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TooltipUI : MonoBehaviour
{
    public static TooltipUI Instance { get; private set; }

    [SerializeField] private RectTransform tooltipPanel;
    [SerializeField] private TMP_Text tooltipName;
    [SerializeField] private TMP_Text tooltipDescription;
    [SerializeField] private TMP_Text tooltipManaCost;
    [SerializeField] private TMP_Text tooltipDamageType;

    private void Awake()
    {
        Instance = this;
        var cg = tooltipPanel.gameObject.GetComponent<CanvasGroup>();
        if (cg == null) cg = tooltipPanel.gameObject.AddComponent<CanvasGroup>();
        cg.blocksRaycasts = false;
        tooltipPanel.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!tooltipPanel.gameObject.activeSelf) return;
        Vector2 mouse = Mouse.current.position.ReadValue();
        tooltipPanel.position = new Vector3(
            mouse.x + tooltipPanel.sizeDelta.x / 2f,
            mouse.y + tooltipPanel.sizeDelta.y / 2f, 0f);
    }

    public static void Show(Move move)
    {
        if (Instance == null || move == null) return;
        bool wasActive = Instance.tooltipPanel.gameObject.activeSelf;
        Instance.tooltipPanel.gameObject.SetActive(true);
        if (!wasActive) AudioManager.Play(SfxId.UiPopup, 0.5f);
        Instance.tooltipName.text = move.Name;
        Instance.tooltipDescription.text = MoveRegistry.GetDescription(move.Name);
        Instance.tooltipManaCost.text = move.ManaCost > 0 ? $"{move.ManaCost} mana" : "Free";

        if (Instance.tooltipDamageType != null)
        {
            switch (move.DamageType)
            {
                case DamageType.Physical:
                    Instance.tooltipDamageType.text = "Physical";
                    Instance.tooltipDamageType.color = new Color(1f, 0.75f, 0.5f);
                    Instance.tooltipDamageType.gameObject.SetActive(true);
                    break;
                case DamageType.Magic:
                    Instance.tooltipDamageType.text = "Magic";
                    Instance.tooltipDamageType.color = new Color(0.7f, 0.55f, 1f);
                    Instance.tooltipDamageType.gameObject.SetActive(true);
                    break;
                default:
                    Instance.tooltipDamageType.gameObject.SetActive(false);
                    break;
            }
        }
    }

    public static void Hide()
    {
        if (Instance == null) return;
        Instance.tooltipPanel.gameObject.SetActive(false);
    }
}