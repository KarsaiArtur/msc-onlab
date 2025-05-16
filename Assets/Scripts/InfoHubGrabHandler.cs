using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class InfoHubGrabHandler : MonoBehaviour
{
    [SerializeField] GameObject UI;
    [SerializeField] InfoHub infoHub;
    private XRGrabInteractable grabInteractable;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectEntered.AddListener(infoHub.OnGrab);
    }

    private void OnDestroy()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrab);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        if (args.interactorObject is XRSocketInteractor)
        {
            UI.SetActive(false);
        }
        else
        {
            UI.GetComponent<InfoHub>().CreateOrUpdateTutorials("Animals");
        }
    }
}
