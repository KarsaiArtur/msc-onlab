using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TutorialObject : InteractiveObject
{
    public ObservableValue<bool> useGravity = new ObservableValue<bool>(false);
    public bool phaseThrough = false;
    public ObservableValue<bool> holdableByPlayer = new ObservableValue<bool>(false);
    public bool showTargetAreas = false;
    [SerializeField] Button createTaskButton;
    [SerializeField] Button createTargetAreaButton;
    [SerializeField] Button toggleTargetAreasButton;
    [SerializeField] Image togglePhaseThroughImage;
    [SerializeField] Image toggleHoldableByPlayerImage;
    [SerializeField] Image toggleGravityImage;
    [SerializeField] Image toggleTargetAreasImage;

    void Start()
    {
        base.Start();
        EnableButtons();

        toggleGravityImage.color = useGravity.Value ? Color.green : Color.red;
        togglePhaseThroughImage.color = phaseThrough ? Color.green : Color.red;
        toggleHoldableByPlayerImage.color = holdableByPlayer.Value ? Color.green : Color.red;
    }

    void EnableButtons()
    {
        createTaskButton.interactable = string.IsNullOrEmpty(taskID);
        createTargetAreaButton.interactable = !string.IsNullOrEmpty(taskID);
        toggleTargetAreasButton.interactable = !string.IsNullOrEmpty(taskID);
    }

    public override void Select()
    {
        base.Select();
        EnableButtons();
    }

    public override void DeleteObject()
    {
        base.DeleteObject();

        ObjectManager.Instance.DestroyObject(this);
    }

    public void ToggleGravity()
    {
        useGravity.Value = !useGravity.Value;
        grabInteractable.useGravity = useGravity.Value;
        toggleGravityImage.color = useGravity.Value ? Color.green : Color.red;
    }

    public void TogglePhaseThrough()
    {
        phaseThrough = !phaseThrough;
        grabInteractable.phaseThrough = phaseThrough;
        togglePhaseThroughImage.color = phaseThrough ? Color.green : Color.red;
        grabInteractable.ResetObject();
    }

    public void ToggleHoldableByPlayer()
    {
        holdableByPlayer.Value = !holdableByPlayer.Value;
        grabInteractable.holdableByPlayer = holdableByPlayer.Value;
        toggleHoldableByPlayerImage.color = holdableByPlayer.Value ? Color.green : Color.red;

        transform.rotation = Quaternion.Euler(rotationEuler.x, rotationEuler.y, rotationEuler.z);
        Debug.Log("Setting position to: " + rotationEuler.x + ", " + rotationEuler.y + ", " + rotationEuler.z);
        Debug.Log("position: " + transform.rotation.x + ", " + transform.rotation.y + ", " + transform.rotation.z);
    }

    public void CreateTask()
    {
        if (taskID == "")
        {
            taskID = Guid.NewGuid().ToString();
            TutorialEditorManager.Instance.CreateTask(taskID);
            EnableButtons();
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

            if (!showTargetAreas)
            {
                ToggleTargetAreas();
            }
        }
    }

    public void ToggleTargetAreas()
    {
        if (taskID != "")
        {
            showTargetAreas = !showTargetAreas;
            toggleTargetAreasImage.color = showTargetAreas ? Color.green : Color.red;
            foreach (var targetArea in ObjectManager.Instance.GetAllTargetAreas())
            {
                if (targetArea.taskID == taskID)
                    targetArea.ShowCollider(showTargetAreas);
            }
        }
    }

    public TutorialObjectData ToData()
    {
        return new TutorialObjectData
        (
            id,
            name,
            transform.position,
            transform.rotation.eulerAngles,
            transform.localScale,
            taskID,
            tagName,
            isLocked,
            useGravity.Value,
            holdableByPlayer.Value
        );
    }

    Vector3 rotationEuler;

    public void FromData(TutorialObjectData objData)
    {
        id = objData.id;
        name = objData.name;
        transform.rotation = Quaternion.Euler(objData.rotation.x, objData.rotation.y, objData.rotation.z);
        rotationEuler = new Vector3(objData.rotation.x, objData.rotation.y, objData.rotation.z);
        Debug.Log("Setting position to: " + objData.rotation.x + ", " + objData.rotation.y + ", " + objData.rotation.z);
        Debug.Log("position: " + transform.rotation.x + ", " + transform.rotation.y + ", " + transform.rotation.z);
        transform.localScale = new Vector3(objData.scale.x, objData.scale.y, objData.scale.z);
        taskID = objData.taskID;
        tagName = objData.tagName;
        isLocked = objData.isLocked;
        useGravity.Value = objData.useGravity;
        holdableByPlayer.Value = objData.holdableByPlayer;
    }

    public void AddHoldableModeChangedAction(UnityAction<bool> action)
    {
        holdableByPlayer.RemoveAllListeners();
        holdableByPlayer.Changed += action;
    }

    public void AddGravityModeChangedAction(UnityAction<bool> action)
    {
        useGravity.RemoveAllListeners();
        useGravity.Changed += action;
    }
}
