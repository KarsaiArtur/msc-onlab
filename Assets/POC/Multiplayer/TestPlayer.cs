using UnityEngine;
using Mirror;

public class TestPlayer : NetworkBehaviour
{
    [Header("Rig References")]
    public GameObject localRig;
    public GameObject remoteRig;

    [Header("Local XR Transforms")]
    public Transform xrHead;

    [Header("Remote Visual Transforms")]
    public Transform head;

    // --- SYNCVARS ---
    [SyncVar] private Vector3 syncedHeadPos;
    [SyncVar] private Quaternion syncedHeadRot;
    private static int counter = 0;
    private int count;

    void Start()
    {
        if (isLocalPlayer)
        {
            localRig.SetActive(true);
            remoteRig.SetActive(false);
        }
        else
        {
            localRig.SetActive(false);
            remoteRig.SetActive(true);
        }
        counter++;
        count = counter;
    }

    void Update()
    {
        if (isLocalPlayer)
        {
            if (isServer)
            {
                // HOST
                syncedHeadPos = xrHead.position;
                syncedHeadRot = xrHead.rotation;
            }
            else
            {
                // CLIENT
                CmdUpdateHead(xrHead.position, xrHead.rotation);
            }
        }
        else
        {
            if (count == 1) 
            {
                Debug.Log(head.gameObject.name);
            }
            // REMOTE PLAYER → itt frissítjük vizuálisan!
            head.position = syncedHeadPos;
            head.rotation = syncedHeadRot;
            if (count == 1) 
            {
                Debug.Log(head.position);
            }
        }
    }

    [Command]
    void CmdUpdateHead(Vector3 pos, Quaternion rot)
    {
        syncedHeadPos = pos;
        syncedHeadRot = rot;
    }
}