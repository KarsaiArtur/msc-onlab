
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SwitchViewButton : MonoBehaviour
{
    [SerializeField] Button button;
    [SerializeField] Image iconImage;
    [SerializeField] InfoHubView linkedView;

    void Start()
    {
        button.onClick.AddListener(ChangeView);
    }

    public void SetView(InfoHubView view)
    {
        linkedView = view;
    }

    public void ChangeView()
    {
        var infoHub = transform.GetComponentInParent<InfoHub>();
        infoHub.ChangeView(linkedView);
    }

    public void SetIcon(Sprite icon)
    {
        iconImage.sprite = icon;
    }
}