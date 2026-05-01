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

    [SyncVar] private Vector3 syncedHeadPos;
    [SyncVar] private Quaternion syncedHeadRot;
    private static int counter = 0;
    private int count;
    public PlayerPresenter playerPresenter 
    {
        get
        {
            return AppInit.Instance.PlayerPresenter;
        }
    }

    void Awake()
    {
        var xrRig = GameObject.FindWithTag("LobbyRig");
        var xrRigHead = xrRig.transform.GetComponentInChildren<Camera>().transform;

        syncedHeadPos = xrRigHead.position;
        syncedHeadRot = xrRigHead.rotation;

        transform.position = Vector3.zero;
        
        if (xrRig != null)
        {
            //TODO: grab infohub from code and set it to the rig, then set the rig active
            //xrRig.SetActive(false);
        }
    }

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

    void LateUpdate()
    {
        if (isLocalPlayer)
        {
            if (isServer)
            {
                syncedHeadPos = xrHead.position;
                syncedHeadRot = xrHead.rotation;
            }
            else
            {
                CmdUpdateHead(xrHead.position, xrHead.rotation);
            }

            var player = playerPresenter.GetCurrentPlayer();

            //Debug.Log(player.name + " " + player.id);
        }
        else
        {
            head.position = syncedHeadPos;
            head.rotation = Quaternion.Euler(head.rotation.eulerAngles.x, syncedHeadRot.eulerAngles.y, head.rotation.eulerAngles.z);
        }
    }

    [Command]
    void CmdUpdateHead(Vector3 pos, Quaternion rot)
    {
        syncedHeadPos = pos;
        syncedHeadRot = rot;
    }
}