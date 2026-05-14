using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System.Linq;
using System.Threading.Tasks;

public class InfoHub : MonoBehaviour
{
    [SerializeField] RectTransform background;
    [SerializeField] InfoHubView viewInstance;
    public UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable xRGrabInteractable;
    [SerializeField] InfoHubViewHandler viewHandler;
    public static (InfoHub, string) currentlyGrabbedInfoHub;

    public void OnGrab(SelectEnterEventArgs args)
    {
        if (xRGrabInteractable.interactorsSelecting.Count == 1)
        {
            if (xRGrabInteractable.interactorsSelecting[0].transform.CompareTag("LeftController"))
            {
                currentlyGrabbedInfoHub = (this, "LeftController");
                if (background.localPosition.x < 0)
                {
                    background.localPosition = new Vector3(background.localPosition.x + background.sizeDelta.x, background.localPosition.y, background.localPosition.z);
                }
            }
            else if (xRGrabInteractable.interactorsSelecting[0].transform.CompareTag("RightController"))
            {
                currentlyGrabbedInfoHub = (this, "RightController");
                if (background.localPosition.x > 0)
                {
                    background.localPosition = new Vector3(background.localPosition.x - background.sizeDelta.x, background.localPosition.y, background.localPosition.z);
                }
            }
        }
    }

    public void OnRelease(SelectExitEventArgs args)
    {
        currentlyGrabbedInfoHub = (null, null);
    }

    void Awake()
    {
        xRGrabInteractable = GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
    }

    public async Task ChangeView(InfoHubView view, List<IHViewElement> paramElements)
    {
        await viewHandler.SetView(view, paramElements);
    }

    public async Task GoBackView()
    {
        await viewHandler.GoBackView();
    }

    public async Task ReBuildView()
    {
        await viewHandler.RebuildCurrentView();
    }

    public void SetCurrentKeyboard(GameObject keyboard)
    {
        viewHandler.SetCurrentKeyboard(keyboard);
    }
}
