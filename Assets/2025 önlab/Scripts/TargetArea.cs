using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class TargetArea : InteractiveObject
{
    int alpha = 1;
    Renderer r;
    BoxCollider bc;
    Material mat;
    Color c;
    public int objectsInside = 0;
    public event EventHandler TargetNumberChanged;

    void Start()
    {
        base.Start();

        r = GetComponentInChildren<Renderer>();
        bc = GetComponent<BoxCollider>();
    }

    public override void DeleteObject()
    {
        GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>().DisableRuntimeTransformGameObj();
        ObjectManager.Instance.DestroyTargetArea(this);
    }

    public void ShowCollider()
    {
        mat = r.material;
        c = mat.color;
        alpha = (alpha + 1) % 2;
        c.a = alpha / 2f;
        mat.color = c;

        bc.isTrigger = alpha == 0;

        Deselect();
    }

    public override void OnGrab()
    {
        base.OnGrab();
        bc.isTrigger = true;
    }


    public override void OnRelease()
    {
        base.OnRelease();
        bc.isTrigger = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (/*play mode &&*/ other.CompareTag("InteractiveObject"))
        {
            var tutorialObject = other.GetComponent<TutorialObject>();
            if (tutorialObject != null && tutorialObject.tagName != null && tagName != null && tutorialObject.tagName == tagName)
            {
                objectsInside++;
                RaiseChange();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (/*play mode &&*/ other.CompareTag("InteractiveObject"))
        {
            var tutorialObject = other.GetComponent<TutorialObject>();
            if (tutorialObject != null && tutorialObject.tagName != null && tagName != null && tutorialObject.tagName == tagName)
            {
                objectsInside--;
                RaiseChange();
            }
        }
    }

    public void RaiseChange()
    {
        TargetNumberChanged?.Invoke(this, EventArgs.Empty);
    }
}
