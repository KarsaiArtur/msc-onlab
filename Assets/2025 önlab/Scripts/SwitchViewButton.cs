
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SwitchViewButton : MonoBehaviour
{
    [SerializeField] Button button;
    [SerializeField] Image iconImage;
    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] public InfoHubView linkedView;
    [SerializeField] Color defaultColor;
    private List<IHViewElement> paramElements;

    void Start()
    {
        button.onClick.AddListener(ChangeView);
    }

    public void SetView(InfoHubView view)
    {
        linkedView = view;
        SetIcon(view.GetIcon());
        SetTitle(view.GetTitle());
    }

    public async void ChangeView()
    {
        if (linkedView == null) return;
        
        var infoHub = transform.GetComponentInParent<InfoHub>();
        await infoHub.ChangeView(linkedView, paramElements);
    }

    public void SetIcon(Sprite icon)
    {
        if (iconImage == null || icon == null) return;
        iconImage.sprite = icon;
    }

    public void SetTitle(string title)
    {
        if (titleText == null || string.IsNullOrEmpty(title)) return;
        titleText.text = title;
    }

    public void AddListener(UnityAction action)
    {
        button.onClick.AddListener(action);
    }

    public void SetSelected(bool isSelected)
    {
        var image = button.GetComponent<Image>();
        image.color = isSelected ? new Color(0.3137f, 0.41f, 0.5490f, 0.92f) : defaultColor;
    }
    public void SetparamElements(List<IHViewElement> elements)
    {
        paramElements = elements;
    }
}