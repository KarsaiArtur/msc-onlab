using Mirror;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;

public class VRPlayer : NetworkBehaviour
{
    public Camera playerCamera;
    void Start()
    {
        var mainCamera = GameObject.FindWithTag("MainCamera");
        mainCamera.gameObject.SetActive(false);

        Debug.Log("VRPlayer Start: " + isLocalPlayer + " - " + gameObject.name);
        if (!isLocalPlayer)
        {
            gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (!isLocalPlayer) return;
        var simulatorObject = GameObject.FindWithTag("MainCamera");
        var simulator =simulatorObject.GetComponent<XRDeviceSimulator>();
        simulator.cameraTransform = playerCamera.transform;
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