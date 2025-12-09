using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class TargetArea : InteractiveObject
{
    Renderer r;
    BoxCollider bc;
    Material mat;
    Color c;
    public int objectsInside = 0;
    public event EventHandler TargetNumberChanged;
    public int startingObjectsInside = 0;

    void Start()
    {
        base.Start();

        Init();

        if (TutorialPlayModeManager.Instance.isInPlayMode)
        {
            ShowCollider(false);
            r.enabled = false;
        }
    }

    protected override void Init()
    {
        base.Init();

        r = GetComponentInChildren<Renderer>();
        bc = GetComponent<BoxCollider>();
        mat = r.material;
        c = mat.color;
    }

    public override void DeleteObject()
    {
        base.DeleteObject();

        ObjectManager.Instance.DestroyTargetArea(this);
    }

    public void ShowCollider(bool active)
    {
        if (mat == null || r == null || bc == null)
        {
            Init();
        }

        c.a = active ? 0.5f : 0f;
        mat.color = c;

        bc.isTrigger = !active;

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
        if (TutorialPlayModeManager.Instance.isInPlayMode && TutorialPlayModeManager.Instance.currentTutorial.tasks[TutorialPlayModeManager.Instance.currentTaskIndex].detectMode == DetectMode.DETECT_OBJECTS && other.CompareTag("InteractiveObject"))
        {
            var tutorialObject = other.GetComponent<TutorialObject>();
            if (tutorialObject != null && tutorialObject.tagName != null && tagName != null && tutorialObject.tagName == tagName)
            {
                objectsInside++;
                RaiseChange();
            }
        }
        if (TutorialPlayModeManager.Instance.isInPlayMode && TutorialPlayModeManager.Instance.currentTutorial.tasks[TutorialPlayModeManager.Instance.currentTaskIndex].detectMode == DetectMode.DETECT_PLAYERS && other.CompareTag("MainCamera"))
        {
            objectsInside++;
            RaiseChange();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (TutorialPlayModeManager.Instance.isInPlayMode && TutorialPlayModeManager.Instance.currentTutorial.tasks[TutorialPlayModeManager.Instance.currentTaskIndex].detectMode == DetectMode.DETECT_OBJECTS && other.CompareTag("InteractiveObject"))
        {
            var tutorialObject = other.GetComponent<TutorialObject>();
            if (tutorialObject != null && tutorialObject.tagName != null && tagName != null && tutorialObject.tagName == tagName)
            {
                objectsInside--;
                RaiseChange();
            }
        }
        if (TutorialPlayModeManager.Instance.isInPlayMode && TutorialPlayModeManager.Instance.currentTutorial.tasks[TutorialPlayModeManager.Instance.currentTaskIndex].detectMode == DetectMode.DETECT_PLAYERS && other.CompareTag("MainCamera"))
        {
            objectsInside--;
            RaiseChange();
        }
    }

    public void RaiseChange()
    {
        TargetNumberChanged?.Invoke(this, EventArgs.Empty);
    }

    public TargetAreaData ToData()
    {
        return new TargetAreaData
        (
            id,
            transform.position,
            transform.rotation.eulerAngles,
            transform.localScale,
            taskID,
            tagName,
            isLocked
        );
    }

    public void FromData(TargetAreaData objData)
    {
        id = objData.id;
        rotationEuler = new Vector3(objData.rotation.x, objData.rotation.y, objData.rotation.z);
        transform.localScale = new Vector3(objData.scale.x, objData.scale.y, objData.scale.z);
        taskID = objData.taskID;
        tagName = objData.tagName;
        isLocked = objData.isLocked;
    }
}
