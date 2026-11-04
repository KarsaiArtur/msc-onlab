//MIT License
//Copyright (c) 2023 DA LAB (https://www.youtube.com/@DA-LAB)
//Permission is hereby granted, free of charge, to any person obtaining a copy
//of this software and associated documentation files (the "Software"), to deal
//in the Software without restriction, including without limitation the rights
//to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
//copies of the Software, and to permit persons to whom the Software is
//furnished to do so, subject to the following conditions:
//The above copyright notice and this permission notice shall be included in all
//copies or substantial portions of the Software.
//THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
//IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
//FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
//AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
//LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
//OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
//SOFTWARE.

using System.Collections.Generic;
using UnityEngine;
using RuntimeHandle;
using UnityEngine.InputSystem;
using System;
using System.Linq;

/**
 * Modified for OpenXR + Input System with the help of GitHub Copilot
 */
public class SelectTransformGizmo : MonoBehaviour
{
    [Header("XR Input")]
    public InputActionProperty useActionLeft;
    public InputActionProperty useActionRight;
    public InputActionProperty thumbstickActionLeft;
    public InputActionProperty thumbstickActionRight;
    CustomXRRayInteractor xrRayInteractorLeft;
    CustomXRRayInteractor xrRayInteractorRight;
    public CustomXRRayInteractor XrRayInteractorLeft
    { 
        get
        { 
            var parent = GameObject.FindGameObjectWithTag("LeftControllerRoot");
            if (parent == null)
            {
                return null;
            }
            xrRayInteractorLeft = parent.GetComponentInChildren<CustomXRRayInteractor>();
            return xrRayInteractorLeft;
        }
    }
    public CustomXRRayInteractor XrRayInteractorRight
    {
        get
        {
            var parent = GameObject.FindGameObjectWithTag("RightControllerRoot");
            if (parent == null)
            {
                return null;
            }
            xrRayInteractorRight = parent.GetComponentInChildren<CustomXRRayInteractor>();
            return xrRayInteractorRight;
        }
    }

    private Transform highlightLeft;
    private Transform highlightRight;
    private Transform selection;
    private RaycastHit raycastHit;
    private RaycastHit raycastHitHandle;
    private GameObject runtimeTransformGameObj;
    private RuntimeTransformHandle runtimeTransformHandle;
    private int runtimeTransformLayer = 7;
    private int runtimeTransformLayerMask;

    private bool isUsingLeft = false;
    private List<HandleType> handleTypes = new() { HandleType.POSITION, HandleType.ROTATION, HandleType.SCALE };
    private float lastChangeTime = 0f;
    private float changeInterval = 0.2f;
    static private SelectTransformGizmo instance;
    static public SelectTransformGizmo Instance
    {
        get
        {
            return instance;
        }
    }

    private void Start()
    {
        useActionLeft.action.Enable();
        useActionRight.action.Enable();
        thumbstickActionLeft.action.Enable();
        thumbstickActionRight.action.Enable();
        runtimeTransformGameObj = new GameObject();
        runtimeTransformHandle = runtimeTransformGameObj.AddComponent<RuntimeTransformHandle>();
        runtimeTransformGameObj.layer = runtimeTransformLayer;
        runtimeTransformLayerMask = 1 << runtimeTransformLayer;
        runtimeTransformHandle.type = HandleType.POSITION;
        runtimeTransformHandle.autoScale = true;
        runtimeTransformHandle.autoScaleFactor = 1.0f;
        runtimeTransformGameObj.SetActive(false);
        runtimeTransformGameObj.GetComponent<RuntimeTransformHandle>().action += () => ActionRight();
        instance = this;
    }

    public void SetProportionalScale(bool proportionalScale)
    {
        runtimeTransformHandle.proportionalScale = proportionalScale;
    }

    void ActionLeft()
    {
        runtimeTransformGameObj.GetComponent<RuntimeTransformHandle>().isSelectPressed = useActionLeft != null && useActionLeft.action != null && useActionLeft.action.IsPressed();
        runtimeTransformGameObj.GetComponent<RuntimeTransformHandle>().wasSelectPressedThisFrame = useActionLeft != null && useActionLeft.action != null && useActionLeft.action.WasPressedThisFrame();
        runtimeTransformGameObj.GetComponent<RuntimeTransformHandle>().wasSelectReleasedThisFrame = useActionLeft != null && useActionLeft.action != null && useActionLeft.action.WasReleasedThisFrame();
    }

    void ActionRight()
    {
        runtimeTransformGameObj.GetComponent<RuntimeTransformHandle>().isSelectPressed = useActionRight != null && useActionRight.action != null && useActionRight.action.IsPressed();
        runtimeTransformGameObj.GetComponent<RuntimeTransformHandle>().wasSelectPressedThisFrame = useActionRight != null && useActionRight.action != null && useActionRight.action.WasPressedThisFrame();
        runtimeTransformGameObj.GetComponent<RuntimeTransformHandle>().wasSelectReleasedThisFrame = useActionRight != null && useActionRight.action != null && useActionRight.action.WasReleasedThisFrame();
    }

    void Update()
    {
        //if (runtimeTransformGameObj.activeSelf)
        {
            if (XrRayInteractorLeft == null || XrRayInteractorRight == null)
                return;

            Ray rayLeft = XrRayInteractorLeft.GetRay();
            Ray rayRight = XrRayInteractorRight.GetRay();

            highlightLeft = null;
            highlightRight = null;
            if (Physics.Raycast(rayLeft, out raycastHit))
            {
                highlightLeft = raycastHit.transform;
                /*if (!(highlightLeft.CompareTag("InteractiveObject") && highlightLeft != selection))
                {
                    highlightLeft = null;
                }*/
            }
            if (Physics.Raycast(rayRight, out raycastHit))
            {
                highlightRight = raycastHit.transform;
                /*if (!(highlightRight.CompareTag("InteractiveObject") && highlightRight != selection))
                {
                    highlightRight = null;
                }*/
            }

            if (useActionLeft.action.WasPressedThisFrame())
            {
                var actualTarget = highlightLeft;
                if (actualTarget != null &&!actualTarget.CompareTag("InteractiveObject"))
                {
                    var parent = actualTarget.transform.GetComponentsInParent<Transform>().FirstOrDefault(t => t.CompareTag("InteractiveObject"));
                    actualTarget = parent;
                }
                ActionPressed(rayLeft, ref actualTarget, ActionLeft, XrRayInteractorLeft, true);
            }

            if (useActionRight.action.WasPressedThisFrame())
            {
                var actualTarget = highlightRight;
                if (actualTarget != null && !actualTarget.CompareTag("InteractiveObject"))
                {
                    var parent = actualTarget.transform.GetComponentsInParent<Transform>().FirstOrDefault(t => t.CompareTag("InteractiveObject"));
                    actualTarget = parent;
                }
                ActionPressed(rayRight, ref actualTarget, ActionRight, XrRayInteractorRight, false);
            }

            ChangeHandleType();
        }
    }

    private void ChangeHandleType()
    {
        Vector2 thumbstickValue;
        if (isUsingLeft)
        {
            thumbstickValue = thumbstickActionLeft.action.ReadValue<Vector2>();
        }
        else
        {
            thumbstickValue = thumbstickActionRight.action.ReadValue<Vector2>();
        }

        if (thumbstickValue.x > 0.5f && Time.time - lastChangeTime >= changeInterval)
        {
            runtimeTransformHandle.type = handleTypes[(handleTypes.IndexOf(runtimeTransformHandle.type) + 1) % handleTypes.Count];
            lastChangeTime = Time.time;
        }
        else if (thumbstickValue.x < -0.5f && Time.time - lastChangeTime >= changeInterval)
        {
            runtimeTransformHandle.type = handleTypes[(handleTypes.IndexOf(runtimeTransformHandle.type) - 1 + handleTypes.Count) % handleTypes.Count];
            lastChangeTime = Time.time;
        }
        else if (Math.Abs(thumbstickValue.y) > 0.5f && Time.time - lastChangeTime >= changeInterval)
        {
            runtimeTransformHandle.space = runtimeTransformHandle.space == HandleSpace.LOCAL ? HandleSpace.WORLD : HandleSpace.LOCAL;
            lastChangeTime = Time.time;
        }

        //if (runtimeTransformGameObj.activeSelf)
        //{
        //    if (Keyboard.current != null)
        //    {
        //        if (Keyboard.current.wKey.wasPressedThisFrame)
        //        {
        //            runtimeTransformHandle.type = HandleType.POSITION;
        //        }
        //        if (Keyboard.current.eKey.wasPressedThisFrame)
        //        {
        //            runtimeTransformHandle.type = HandleType.ROTATION;
        //        }
        //        if (Keyboard.current.rKey.wasPressedThisFrame)
        //        {
        //            runtimeTransformHandle.type = HandleType.SCALE;
        //        }
        //        if (Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed)
        //        {
        //            if (Keyboard.current.gKey.wasPressedThisFrame)
        //            {
        //                runtimeTransformHandle.space = HandleSpace.WORLD;
        //            }
        //            if (Keyboard.current.lKey.wasPressedThisFrame)
        //            {
        //                runtimeTransformHandle.space = HandleSpace.LOCAL;
        //            }
        //        }
        //    }
        //}
    }

    private void ActionPressed(Ray ray, ref Transform highlight, Action action, CustomXRRayInteractor xrRayInteractor, bool isLeft)
    {
        if (highlight == null)
            return;

        ApplyLayerToChildren(runtimeTransformGameObj);

        if (runtimeTransformGameObj.activeSelf && runtimeTransformHandle.target == highlight)
        {
            runtimeTransformGameObj.GetComponent<RuntimeTransformHandle>().action += () => action();
            runtimeTransformGameObj.GetComponent<RuntimeTransformHandle>().rayOrigin = xrRayInteractor.transform;
            isUsingLeft = isLeft;
        }
        /*ApplyLayerToChildren(runtimeTransformGameObj);
        if (Physics.Raycast(ray, out raycastHit))
        {
            if (runtimeTransformGameObj.activeSelf && runtimeTransformHandle.target == raycastHit.transform)
            {
                runtimeTransformGameObj.GetComponent<RuntimeTransformHandle>().action += () => action();
                runtimeTransformGameObj.GetComponent<RuntimeTransformHandle>().rayOrigin = xrRayInteractor.transform;
                isUsingLeft = isLeft;
            }

            //if (Physics.Raycast(ray, out raycastHitHandle, Mathf.Infinity, runtimeTransformLayerMask))
            //{
            //    // Handle interaction with gizmo
            //}
            //else if (highlight)
            //{
                //ObjectGrabInteractable objectGrabInteractable = raycastHit.transform.gameObject.GetComponent<ObjectGrabInteractable>();
                //if (objectGrabInteractable != null && !objectGrabInteractable.isSelected)
                //{
                //    runtimeTransformGameObj.GetComponent<RuntimeTransformHandle>().action += () => action();
                //    runtimeTransformGameObj.GetComponent<RuntimeTransformHandle>().rayOrigin = xrRayInteractor.transform;
                //    isUsingLeft = isLeft;
                //    //selection = raycastHit.transform;
                //    //runtimeTransformHandle.target = selection;
                //    //runtimeTransformGameObj.SetActive(true);
                //    //highlight = null;
                //}
            //}
            //else
            //{
            //    if (selection)
            //    {
            //        //DisableRuntimeTransformGameObj();
            //    }
            //}
        }
        //else
        //{
        //    if (selection)
        //    {
        //        //DisableRuntimeTransformGameObj();
        //    }
        //}*/
    }

    public void DisableRuntimeTransformGameObj()
    {
        selection = null;
        runtimeTransformGameObj?.SetActive(false);
    }

    public void EnableRuntimeTransformGameObj(Transform transform)
    {
        selection = transform;
        runtimeTransformHandle.target = selection;
        runtimeTransformGameObj.SetActive(!runtimeTransformGameObj.activeSelf);
    }

    public void SelectWithLeftController(Transform target)
    {
        if (target == null || !runtimeTransformGameObj.activeSelf)
            return;

        var leftInteractor = XrRayInteractorLeft;

        if (leftInteractor == null)
        {
            Debug.LogWarning("Left controller ray interactor not found.");
            return;
        }

        var actualTarget = target;

        ActionPressed(
            leftInteractor.GetRay(),
            ref actualTarget,
            ActionLeft,
            leftInteractor,
            true
        );
    }

    private void ApplyLayerToChildren(GameObject parentGameObj)
    {
        foreach (Transform transform1 in parentGameObj.transform)
        {
            int layer = parentGameObj.layer;
            transform1.gameObject.layer = layer;
            foreach (Transform transform2 in transform1)
            {
                transform2.gameObject.layer = layer;
                foreach (Transform transform3 in transform2)
                {
                    transform3.gameObject.layer = layer;
                    foreach (Transform transform4 in transform3)
                    {
                        transform4.gameObject.layer = layer;
                        foreach (Transform transform5 in transform4)
                        {
                            transform5.gameObject.layer = layer;
                        }
                    }
                }
            }
        }
    }
}
