
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SwitchViewButton : MonoBehaviour
{
    [SerializeField] Button button;
    [SerializeField] Image iconImage;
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
    }

    public async void ChangeView()
    {
        if (linkedView == null) return;
        
        var infoHub = transform.GetComponentInParent<InfoHub>();
        Debug.Log("Switching to view: " + infoHub);
        await infoHub.ChangeView(linkedView, paramElements);
    }

    public void SetIcon(Sprite icon)
    {
        if (iconImage == null || icon == null) return;
        iconImage.sprite = icon;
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