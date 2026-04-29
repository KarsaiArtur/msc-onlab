using Mirror;
using UnityEngine;

public class VRPlayer : NetworkBehaviour
{
    void Start()
    {
        var mainCamera = GameObject.FindWithTag("MainCamera");
        mainCamera.gameObject.SetActive(false);

        if (!isLocalPlayer)
        {
            gameObject.SetActive(false);
        }
    }
    /*public Camera playerCamera;
    public Transform head;
    public Transform leftHand;
    public Transform rightHand;

    public Transform headRig;
    public Transform leftHandRig;
    public Transform rightHandRig;

    void Start()
    {
        if (!isLocalPlayer)
        {
            playerCamera.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (!isLocalPlayer) return;

        head.position = headRig.position;
        head.rotation = headRig.rotation;

        leftHand.position = leftHandRig.position;
        leftHand.rotation = leftHandRig.rotation;

        rightHand.position = rightHandRig.position;
        rightHand.rotation = rightHandRig.rotation;
    }*/
}