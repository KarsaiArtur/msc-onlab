using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System.Linq;

public class InfoHub : MonoBehaviour
{
    [SerializeField] RectTransform background;
    [SerializeField] InfoHubView viewInstance;
    UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable xRGrabInteractable;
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
        xRGrabInteractable = GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
    }

    public void ChangeView(InfoHubView view, List<IHViewElement> paramElements)
    {
        viewHandler.SetView(view, paramElements);
    }

    public void GoBackView()
    {
        viewHandler.GoBackView();
    }

    public void ReBuildView()
    {
        viewHandler.RebuildCurrentView();
    }

    public void SetCurrentKeyboard(GameObject keyboard)
    {
        viewHandler.SetCurrentKeyboard(keyboard);
    }
}
