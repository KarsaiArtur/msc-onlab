using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PingTypeSelectorItem : MonoBehaviour
{
    [SerializeField] private Image icon;

    public RectTransform RectTransform => (RectTransform)transform;

    public void SetVisual(PingVisual visual)
    {
        icon.sprite = visual.SelectorSprite;
    }

    public void SetSelected(
        bool selected,
        float smallSize,
        float bigSize,
        float duration,
        bool animate)
    {
        float size = selected ? bigSize : smallSize;
        float labelScale = selected ? 1f : 0.85f;

        RectTransform iconRect = icon.rectTransform;

        iconRect.DOKill();

        Vector2 targetSize = new Vector2(size, size);

        if (animate)
        {
            iconRect.DOSizeDelta(targetSize, duration)
                .SetEase(Ease.OutQuad);
        }
        else
        {
            iconRect.sizeDelta = targetSize;
        }
    }

    public void KillTweens()
    {
        RectTransform.DOKill();
        icon.rectTransform.DOKill();
    }
}