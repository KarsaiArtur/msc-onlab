using System.Collections;
using System.Collections.Generic;
using Mirror;
using UnityEngine;


public class SocketRespawner : MonoBehaviour
{
    public GameObject objectPrefab;
    protected GameObject spawnedObject;
    protected UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor socket;
    private float time = 0f;
    [SerializeField] float timeBetweenSpawns = 1f;
    [SerializeField] float distanceForSpawn = 5f;

    private void Start()
    {
        socket = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor>();
        RespawnObject();
    }

    private void Update()
    {
        if (socket.interactablesSelected.Count == 0 && spawnedObject != null)
        {
            time += Time.deltaTime;
            if (Vector3.Distance(transform.position, spawnedObject.transform.position) > distanceForSpawn || time >= timeBetweenSpawns)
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
            //NetworkServer.Spawn(spawnedObject);
            var grabbable = spawnedObject.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

            if (grabbable != null)
            {
                socket.StartManualInteraction((UnityEngine.XR.Interaction.Toolkit.Interactables.IXRSelectInteractable)grabbable);
            }
        }
    }
}
