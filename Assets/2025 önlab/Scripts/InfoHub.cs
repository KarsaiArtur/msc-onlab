using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System.Linq;

public class InfoHub : MonoBehaviour
{
    [SerializeField] RectTransform background;
    [SerializeField] InfoHubView viewInstance;
    XRGrabInteractable xRGrabInteractable;
    static List<IHTutorial> tutorials;
    [SerializeField] InfoHubViewHandler viewHandler;

    public void OnGrab(SelectEnterEventArgs args)
    {
        if (xRGrabInteractable.interactorsSelecting.Count == 1)
        {
            if (xRGrabInteractable.interactorsSelecting[0].transform.CompareTag("LeftController"))
            {
                if (background.localPosition.x < 0)
                {
                    background.localPosition = new Vector3(background.localPosition.x + background.sizeDelta.x, background.localPosition.y, background.localPosition.z);
                }
            }
            else if (xRGrabInteractable.interactorsSelecting[0].transform.CompareTag("RightController"))
            {
                if (background.localPosition.x > 0)
                {
                    background.localPosition = new Vector3(background.localPosition.x - background.sizeDelta.x, background.localPosition.y, background.localPosition.z);
                }
            }
        }
    }

    void Awake()
    {
        xRGrabInteractable = GetComponentInParent<XRGrabInteractable>();
        if (tutorials == null)
        {
            tutorials ??= HttpService.Instance.LoadTutorialTitlesFromJson("tutorials");
        }
    }

    public void ChangeView(InfoHubView view)
    {
        viewHandler.SetView(view);
    }
    
    public void SaveTutorial()
    {
        HttpService.Instance.SaveTutorial();
    }
}
