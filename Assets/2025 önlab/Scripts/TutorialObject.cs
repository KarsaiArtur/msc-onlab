using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TutorialObject : InteractiveObject
{
    private GravityPresenter presenter;

    public void SetPresenter(GravityPresenter presenter)
    {
        this.presenter = presenter;
        presenter.AddListenerOnGravityChanged(OnGravityChanged);
    }

    public void ToggleGravity()
    {
        presenter.ToggleGravity("todo");
    }

    private void OnGravityChanged(GravityChangedEventArgs args)
    {
        Debug.Log("Gravity changed: " + args.useGravity);
        Debug.Log("Object ID: " + args.objectId);
        Debug.Log("Current ID: " + id);

        if (args.objectId == id) {
            grabInteractable.useGravity = args.useGravity;
            toggleGravityImage.color = args.useGravity ? Color.green : Color.red;
        }
    }

    //********************************************************************************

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

        SetGrabInteractableOptions();
    }

    private void SetGrabInteractableOptions()
    {
        grabInteractable.useGravity = useGravity.Value;
        grabInteractable.phaseThrough = phaseThrough;
        grabInteractable.holdableByPlayer = holdableByPlayer.Value;

        grabInteractable.ResetObject();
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

        TutorialEditorManager.Instance.GetAllTutorialTasks().RemoveAll(t => t.id == taskID);

        ObjectManager.Instance.DestroyObject(this);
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

    public void FromData(TutorialObjectData objData)
    {
        id = objData.id;
        name = objData.name;
        rotationEuler = new Vector3(objData.rotation.x, objData.rotation.y, objData.rotation.z);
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

    public void ResetHoldableModeChangedAction()
    {
        holdableByPlayer.RemoveAllListeners();
    }

    public void ResetGravityModeChangedAction()
    {
        useGravity.RemoveAllListeners();
    }
}
