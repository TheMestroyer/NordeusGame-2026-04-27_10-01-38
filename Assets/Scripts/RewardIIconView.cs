using UnityEngine;
using UnityEngine.UI;

public class RewardIconView : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    public void SetIcon(Sprite s) { if (iconImage != null) iconImage.sprite = s; }
}