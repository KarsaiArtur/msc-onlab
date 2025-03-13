using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SocketRespawner : MonoBehaviour
{
    public GameObject objectPrefab;
    public string childObjectName;
    private GameObject childObject;
    private XRSocketInteractor socket;

    private void Start()
    {
        socket = GetComponent<XRSocketInteractor>();
        RespawnObject();
    }

    private void Update()
    {
        if (socket.selectTarget == null)
        {
            RespawnObject();
        }
    }

    private void RespawnObject()
    {
        if (objectPrefab != null)
        {
            GameObject newObject = Instantiate(objectPrefab, transform.position, transform.rotation);
            var grabbable = newObject.GetComponent<XRGrabInteractable>();

            if (grabbable != null)
            {
                socket.StartManualInteraction(grabbable);
                childObject = grabbable.transform.Find(childObjectName)?.gameObject;
                childObject.SetActive(false);
            }
        }
    }
}
