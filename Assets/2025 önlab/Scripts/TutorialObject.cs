using System;
using UnityEngine;
using UnityEngine.UIElements;

public class TutorialObject : InteractiveObject
{
    public bool isLocked = false;
    public bool useGravity = false;
    public bool phaseThrough = false;
    public bool holdableByPlayer = false;
    ObjectGrabInteractable grabInteractable;

    void Start()
    {
        base.Start();

        grabInteractable = GetComponent<ObjectGrabInteractable>();
    }

    public override void DeleteObject()
    {
        GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>().DisableRuntimeTransformGameObj();
        ObjectManager.Instance.DestroyObject(this);
    }

    public void TurnOffCollider()
    {

    }

    public void ToggleIsLocked()
    {
        isLocked = !isLocked;
        grabInteractable.isLocked = isLocked;
    }

    public void ToggleGravity()
    {
        useGravity = !useGravity;
        grabInteractable.useGravity = useGravity;
    }

    public void TogglePhaseThrough()
    {
        phaseThrough = !phaseThrough;
        grabInteractable.phaseThrough = phaseThrough;
    }

    public void ToggleHoldableByPlayer()
    {
        holdableByPlayer = !holdableByPlayer;
        grabInteractable.holdableByPlayer = holdableByPlayer;
    }

    public void CreateTask()
    {
        if (taskID == "")
        {
            taskID = Guid.NewGuid().ToString();
            TutorialEditorManager.Instance.CreateTask(taskID);
        }
    }

    public void CreateTargetArea()
    {
        if (taskID != "")
        {
            var tA = Instantiate(ObjectManager.Instance.targetAreaPrefab, new Vector3(transform.position.x + 0.5f, transform.position.y, transform.position.z), Quaternion.identity);
            tA.id = Guid.NewGuid().ToString();
            tA.taskID = taskID;
            ObjectManager.Instance.AddTargetArea(tA);
        }
    }

    public void ToggleTargetAreas()
    {
        if (taskID != "")
        {
            foreach (var targetArea in ObjectManager.Instance.GetAllTargetAreas())
            {
                if (targetArea.taskID == taskID)
                    targetArea.ShowCollider();
            }
        }
    }
}
