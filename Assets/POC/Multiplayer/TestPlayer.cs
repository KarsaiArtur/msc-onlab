using UnityEngine;
using Mirror;

public class TestPlayer : NetworkBehaviour
{
    [Header("Rig References")]
    public GameObject localRig;
    public GameObject remoteRig;

    [Header("Local XR Transforms")]
    public Transform xrHead;
    //public Transform xrLeftHand;
    //public Transform xrRightHand;

    [Header("Remote Visual Transforms")]
    public Transform head;
    //public Transform leftHand;
    //public Transform rightHand;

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
    }

    void Update()
    {
        if (!isLocalPlayer) return;

        // Lokális XR mozgás elküldése a szervernek
        CmdUpdateTransforms(
            xrHead.position, xrHead.rotation//,
            //xrLeftHand.position, xrLeftHand.rotation,
            //xrRightHand.position, xrRightHand.rotation
        );
    }

    [Command]
    void CmdUpdateTransforms(
        Vector3 headPos, Quaternion headRot/*,
        //Vector3 leftPos, Quaternion leftRot,
        //Vector3 rightPos, Quaternion rightRot*/)
    {
        // szerveren beállítjuk
        RpcUpdateTransforms(
            headPos, headRot//,
            //leftPos, leftRot,
            //rightPos, rightRot
        );
    }

    [ClientRpc]
    void RpcUpdateTransforms(
        Vector3 headPos, Quaternion headRot/*,
        //Vector3 leftPos, Quaternion leftRot,
        //Vector3 rightPos, Quaternion rightRot*/)
    {
        if (isLocalPlayer) return;

        head.position = headPos;
        head.rotation = headRot;

        //leftHand.position = leftPos;
        //leftHand.rotation = leftRot;

        //rightHand.position = rightPos;
        //rightHand.rotation = rightRot;
    }
}