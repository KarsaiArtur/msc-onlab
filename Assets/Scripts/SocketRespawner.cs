using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SocketRespawner : MonoBehaviour
{
    public GameObject objectPrefab;
    protected GameObject spawnedObject;
    protected XRSocketInteractor socket;
    public float time = 0f;

    private void Start()
    {
        socket = GetComponent<XRSocketInteractor>();
        RespawnObject();
    }

    private void Update()
    {
        if (socket.interactablesSelected.Count == 0 && spawnedObject != null)
        {
            time += Time.deltaTime;
            if (Vector3.Distance(transform.position, spawnedObject.transform.position) > 1f || time >= 5)
            {
                time = 0;
                RespawnObject();
            }
        }
    }

    protected virtual void RespawnObject()
    {
        if (objectPrefab != null)
        {
            spawnedObject = Instantiate(objectPrefab, transform.position, transform.rotation);
            var grabbable = spawnedObject.GetComponent<XRGrabInteractable>();

            if (grabbable != null)
            {
                socket.StartManualInteraction((IXRSelectInteractable)grabbable);
                Debug.Log(grabbable);
            }
        }
    }
}
