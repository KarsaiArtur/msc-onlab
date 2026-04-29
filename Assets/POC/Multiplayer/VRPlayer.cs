using Mirror;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;

public class VRPlayer : NetworkBehaviour
{
    public Camera playerCamera;
    public GameObject leftRayInteractor;
    public GameObject leftTeleportInteractor;
    public GameObject rightRayInteractor;
    public GameObject rightTeleportInteractor;
    public XROrigin xrOrigin;
    public ActionBasedController leftController;
    public ActionBasedController rightController;

    void Start()
    {
        var mainCamera = GameObject.FindWithTag("MainCamera");
        if (mainCamera != null)
        {
            mainCamera.gameObject.SetActive(false);
        }
        if (isLocalPlayer)
        {
            var simulatorObject = GameObject.FindWithTag("DeviceSimulator");
            if (simulatorObject != null)
            {
                var simulator = simulatorObject.GetComponent<XRDeviceSimulator>();
                simulator.cameraTransform = playerCamera.transform;
            }
        }

        /*if (!isLocalPlayer)
        {
            playerCamera.gameObject.SetActive(false);

            leftRayInteractor.SetActive(false);
            leftTeleportInteractor.SetActive(false);
            rightRayInteractor.SetActive(false);
            rightTeleportInteractor.SetActive(false);

            //xrOrigin.gameObject.SetActive(false);
        }*/
    }
    /*void Start()
    {
        var mainCamera = GameObject.FindWithTag("MainCamera");
        if (mainCamera != null)
        {
            mainCamera.gameObject.SetActive(false);
        }

        if (!isLocalPlayer)
        {
            playerCamera.gameObject.SetActive(false);
            leftRayInteractor.gameObject.SetActive(false);
            leftTeleportInteractor.gameObject.SetActive(false);
            rightRayInteractor.gameObject.SetActive(false);
            rightTeleportInteractor.gameObject.SetActive(false);
            xrOrigin.enabled = false;
            leftController.enabled = false;
            rightController.enabled = false;
        }
    }

    void Update()
    {
        if (!isLocalPlayer) return;
        var simulatorObject = GameObject.FindWithTag("DeviceSimulator");
        var simulator = simulatorObject.GetComponent<XRDeviceSimulator>();
        simulator.cameraTransform = playerCamera.transform;
    }*/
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