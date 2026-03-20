using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TutorialObject : InteractiveObject
{
    private TutorialObjectPresenter presenter;

    public void SetPresenter(TutorialObjectPresenter presenter)
    {
        this.presenter = presenter;
        presenter.AddListenerOnGravityChanged(OnGravityChanged);
        presenter.AddListenerOnPhaseThroughChanged(OnPhaseTroughChanged);
        presenter.AddListenerOnSelectedChanged(OnSelectedChanged);
        presenter.AddListenerOnLockedChanged(OnLockedChanged);
        presenter.AddListenerOnDeleted(OnDeleted);
        presenter.AddListenerOnHoldableChanged(OnHoldableChanged);

        presenter.AddObject(ToData());
    }

    public void ToggleGravity()
    {
        presenter.ToggleGravity();
    }

    private void OnGravityChanged(GravityChangedEventArgs args)
    {
        if (args.objectId == id) {
            grabInteractable.useGravity = args.useGravity;
            toggleGravityImage.color = args.useGravity ? Color.green : Color.red;
        }
    }

    public void TogglePhaseThrough()
    {
        presenter.TogglePhaseThrough();
    }

    private void OnPhaseTroughChanged(PhaseThroughChangedEventArgs args)
    {
        if (args.objectId == id) {
            grabInteractable.phaseThrough = args.phaseThrough;
            togglePhaseThroughImage.color = args.phaseThrough ? Color.green : Color.red;
            grabInteractable.ResetObject();
        }
    }

    public override void Select()
    {
        base.Select();
        presenter.SelectTutorialObject(id);
        EnableButtons();
    }

    public override void Deselect()
    {
        base.Deselect();
        presenter.SelectTutorialObject(null);
    }

    public void ToggleLocked()
    {
        presenter.ToggleTutorialObjectLocked();
    }

    public override void DeleteObject()
    {
        base.DeleteObject();

        TutorialEditorManager.Instance.GetAllTutorialTasks().RemoveAll(t => t.id == taskID);

        presenter.RemoveTutorialObject(id, taskID);
    }

    public void OnDeleted(TutorialObjectDeletedEventArgs args)
    {
        if (args.objectId == id) {
            RemoveListeners();
            
            Destroy(gameObject);
        }
    }

    public void OnHoldableChanged(HoldableChangedEventArgs args)
    {
        if (args.objectId == id) {
            grabInteractable.holdableByPlayer = args.holdableByPlayer;
            toggleHoldableByPlayerImage.color = args.holdableByPlayer ? Color.green : Color.red;
        }
    }

    public void ToggleHoldableByPlayer()
    {
        presenter.ToggleHoldableByPlayer();
    }

    private void RemoveListeners()
    {
        if (presenter == null) return;
        
        presenter.RemoveListenerOnSelectedChanged(OnSelectedChanged);
        presenter.RemoveListenerOnDeleted(OnDeleted);
        presenter.RemoveListenerOnLockedChanged(OnLockedChanged);
        presenter.RemoveListenerOnGravityChanged(OnGravityChanged);
        presenter.RemoveListenerOnPhaseThroughChanged(OnPhaseTroughChanged);
        presenter.RemoveListenerOnHoldableChanged(OnHoldableChanged);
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
            ObjectManager.Instance.CreateNewTargetArea(this);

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
            holdableByPlayer.Value,
            phaseThrough
        );
    }

    public void FromData(TutorialObjectData objData)
    {
        id = objData.Id;
        name = objData.name;
        rotationEuler = new Vector3(objData.rotation.x, objData.rotation.y, objData.rotation.z);
        transform.localScale = new Vector3(objData.scale.x, objData.scale.y, objData.scale.z);
        taskID = objData.taskID;
        tagName = objData.tagName;
        isLocked = objData.isLocked;
        useGravity.Value = objData.useGravity;
        holdableByPlayer.Value = objData.holdableByPlayer;
        phaseThrough = objData.phaseThrough;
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
