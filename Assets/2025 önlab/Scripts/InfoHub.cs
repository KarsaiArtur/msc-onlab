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
    [SerializeField] RectTransform menuPanelTransform;
    [SerializeField] InfoHubMenu menuPanel;
    [SerializeField] GameObject tablet;
    [SerializeField] float menuGap;
    [SerializeField] float defaultOffset;
    bool isGrabbed = false;
    public TutorialPresenter tutorialPresenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }

        public void OnGrab(SelectEnterEventArgs args)
    {
        if (xRGrabInteractable.interactorsSelecting.Count == 1)
        {
            float menuOffset = background.sizeDelta.x / 2f + menuPanelTransform.sizeDelta.x / 2f + menuGap;

            if (xRGrabInteractable.interactorsSelecting[0].transform.CompareTag("LeftController"))
            {
                if (background.localPosition.x < 0)
                {
                    background.localPosition = new Vector3(background.localPosition.x + background.sizeDelta.x, background.localPosition.y, background.localPosition.z);
                    menuPanelTransform.localPosition = new Vector3(defaultOffset + menuOffset, menuPanelTransform.localPosition.y, menuPanelTransform.localPosition.z);
                    menuPanel.SetDirection(true);
                }
            }
            else if (xRGrabInteractable.interactorsSelecting[0].transform.CompareTag("RightController"))
            {
                if (background.localPosition.x > 0)
                {
                    background.localPosition = new Vector3(background.localPosition.x - background.sizeDelta.x, background.localPosition.y, background.localPosition.z);
                    menuPanelTransform.localPosition = new Vector3(defaultOffset - background.sizeDelta.x - menuOffset, menuPanelTransform.localPosition.y, menuPanelTransform.localPosition.z);
                    menuPanel.SetDirection(false);
                }
            }
        }
    }

    void Awake()
    {
        xRGrabInteractable = GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        tutorialPresenter.AddListenerOnTutorialTakeScreenshotRequested(OnTutorialTakeScreenshotRequested);
        tutorialPresenter.AddListenerOnTutorialScreenshotTaken(OnTutorialScreenshotTaken);
    }

    void OnDestroy()
    {
        tutorialPresenter.RemoveListenerOnTutorialTakeScreenshotRequested(OnTutorialTakeScreenshotRequested);
        tutorialPresenter.RemoveListenerOnTutorialScreenshotTaken(OnTutorialScreenshotTaken);
    }

    public void OnTutorialTakeScreenshotRequested(System.EventArgs args)
    {
        gameObject.SetActive(false);
        tablet.SetActive(false);
    }

    public void OnTutorialScreenshotTaken(System.EventArgs args)
    {
        var xRGrabInteractable = GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        var isGrabbed = IsInfoHubGrabbed(xRGrabInteractable);
        gameObject.SetActive(isGrabbed);
        tablet.SetActive(true);
    }

    public bool IsInfoHubGrabbed(UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable xRGrabInteractable)
    {
        if (xRGrabInteractable == null || xRGrabInteractable.interactorsSelecting.Count == 0)
        {
            return false;
        }
        if (xRGrabInteractable.interactorsSelecting[0].transform.CompareTag("LeftController") || xRGrabInteractable.interactorsSelecting[0].transform.CompareTag("RightController"))
        {
            return true;
        }
        return false;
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
