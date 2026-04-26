using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TutorialObject : InteractiveObject
{
    public TutorialObjectPresenter TutorialObjectPresenter
    {
        get
        {
            return AppInit.Instance.TutorialObjectPresenter;
        }
    }
    public TutorialTaskPresenter TutorialTaskPresenter
    {
        get
        {
            return AppInit.Instance.TutorialTaskPresenter;
        }
    }
    public TutorialPresenter TutorialPresenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }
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
        
        Initialize();
    }

    public void SetPresenter()
    {
        TutorialObjectPresenter.AddListenerOnGravityChanged(OnGravityChanged);
        TutorialObjectPresenter.AddListenerOnPhaseThroughChanged(OnPhaseTroughChanged);
        TutorialObjectPresenter.AddListenerOnSelectedChanged(OnSelectedChanged);
        TutorialObjectPresenter.AddListenerOnLockedChanged(OnLockedChanged);
        TutorialObjectPresenter.AddListenerOnDeleted(OnDeleted);
        TutorialObjectPresenter.AddListenerOnHoldableChanged(OnHoldableChanged);
        TutorialObjectPresenter.AddListenerOnTargetAreaToggled(OnTargetAreaToggled);
        TutorialTaskPresenter.AddListenerOnRemoved(OnTutorialTaskRemoved);
        AppInit.Instance.TutorialTaskPresenter.AddListenerOnAdded(OnTaskAdded);
    }

    private void RemoveListeners()
    {
        if (TutorialObjectPresenter == null) return;
        
        TutorialObjectPresenter.RemoveListenerOnSelectedChanged(OnSelectedChanged);
        TutorialObjectPresenter.RemoveListenerOnDeleted(OnDeleted);
        TutorialObjectPresenter.RemoveListenerOnLockedChanged(OnLockedChanged);
        TutorialObjectPresenter.RemoveListenerOnGravityChanged(OnGravityChanged);
        TutorialObjectPresenter.RemoveListenerOnPhaseThroughChanged(OnPhaseTroughChanged);
        TutorialObjectPresenter.RemoveListenerOnHoldableChanged(OnHoldableChanged);
        TutorialObjectPresenter.RemoveListenerOnTargetAreaToggled(OnTargetAreaToggled);
        AppInit.Instance.TutorialTaskPresenter.RemoveListenerOnAdded(OnTaskAdded);
    }

    public void Initialize()
    {
        var tutorialObjectData = TutorialObjectPresenter.GetTutorialObjectById(id);

        EnableButtons(tutorialObjectData);

        toggleLockImage.color = tutorialObjectData.isLocked ? Color.green : Color.red;
        toggleGravityImage.color = tutorialObjectData.useGravity ? Color.green : Color.red;
        togglePhaseThroughImage.color = tutorialObjectData.phaseThrough ? Color.green : Color.red;
        toggleHoldableByPlayerImage.color = tutorialObjectData.holdableByPlayer ? Color.green : Color.red;

        SetGrabInteractableOptions(tutorialObjectData);
    }

    private void OnTutorialTaskRemoved(TutorialTaskRemovedEventArgs args)
    {
        if (args.tutorialObjectId == id)
        {
            TutorialObjectPresenter.SetTaskId("");
            var tutorialObjectData = TutorialObjectPresenter.GetTutorialObjectById(id);
            EnableButtons(tutorialObjectData);
            toggleTargetAreasImage.color = Color.red;
        }
    }

    public void ToggleGravity()
    {
        TutorialObjectPresenter.ToggleGravity();
    }

    private void OnGravityChanged(GravityChangedEventArgs args)
    {
        if (args.objectId == id)
        {
            grabInteractable.useGravity = args.useGravity;
            toggleGravityImage.color = args.useGravity ? Color.green : Color.red;
        }
    }

    public void TogglePhaseThrough()
    {
        TutorialObjectPresenter.TogglePhaseThrough();
    }

    private void OnPhaseTroughChanged(PhaseThroughChangedEventArgs args)
    {
        if (args.objectId == id)
        {
            grabInteractable.phaseThrough = args.phaseThrough;
            togglePhaseThroughImage.color = args.phaseThrough ? Color.green : Color.red;
            grabInteractable.ResetObject();
        }
    }

    public override void Select()
    {
        base.Select();
        TutorialObjectPresenter.SelectTutorialObject(id);
        EnableButtons(TutorialObjectPresenter.GetTutorialObjectById(id));
    }

    public override void Deselect()
    {
        base.Deselect();
        TutorialObjectPresenter.SelectTutorialObject(null);
    }

    public override void SetTransform()
    {
        TutorialObjectPresenter.SetTutorialObjectTransform(id, transform.position, transform.rotation.eulerAngles, transform.localScale);
    }

    public void ToggleLocked()
    {
        TutorialObjectPresenter.ToggleTutorialObjectLocked();
    }

    public override void DeleteObject()
    {
        base.DeleteObject();

        TutorialObjectPresenter.RemoveTutorialObject(id);
    }

    public void OnDeleted(TutorialObjectDeletedEventArgs args)
    {
        if (args.objectId == id)
        {
            RemoveListeners();
            Destroy(gameObject);
        }
    }

    public void OnHoldableChanged(HoldableChangedEventArgs args)
    {
        if (args.objectId == id)
        {
            grabInteractable.holdableByPlayer = args.holdableByPlayer;
            toggleHoldableByPlayerImage.color = args.holdableByPlayer ? Color.green : Color.red;
        }
    }

    public void ToggleHoldableByPlayer()
    {
        TutorialObjectPresenter.ToggleHoldableByPlayer();
    }

    public void CreateTargetArea()
    {
        var tutorialObjectData = TutorialObjectPresenter.GetTutorialObjectById(id);
        var tutorialId = TutorialPresenter.GetTutorial().id;

        ObjectManager.Instance.CreateTargetAreaFromData(new TargetAreaDto
        (
            MongoIdGenerator.Generate(),
            tutorialId,
            new Vector3(transform.position.x + 0.5f, transform.position.y, transform.position.z),
            Quaternion.identity.eulerAngles,
            Vector3.one,
            tutorialObjectData.taskId,
            "",
            false,
            false,
            true,
            true
        ));

        if (!tutorialObjectData.showTargetAreas)
        {
            ToggleTargetAreas();
        }
    }

    public void ToggleTargetAreas()
    {
        TutorialObjectPresenter.ToggleTargetAreas();
    }

    public void OnTargetAreaToggled(TargetAreaColliderChangedEventArgs args)
    {
        if (args.taskId != null && args.objectId == id)
        {
            toggleTargetAreasImage.color = args.ColliderEnabled ? Color.green : Color.red;
        }
    }

    public void CreateTask()
    {
        var tutorialId = TutorialPresenter.GetTutorial().id;
        var newtaskId = MongoIdGenerator.Generate();
        TutorialObjectPresenter.SetTaskId(newtaskId);
        AppInit.Instance.TutorialTaskPresenter.CreateTutorialTask(newtaskId, id, tutorialId);
    }

    public void OnTaskAdded(EventArgs args)
    {
        EnableButtons(TutorialObjectPresenter.GetTutorialObjectById(id));
    }

    public void DuplicateTutorialObject()
    {
        var tutorialObjectData = TutorialObjectPresenter.GetTutorialObjectById(id);
        var tutorialId = TutorialPresenter.GetTutorial().id;
        ObjectManager.Instance.CreateTutorialObjectFromData(new TutorialObjectDto
        (
            MongoIdGenerator.Generate(),
            tutorialId,
            name + "_Copy",
            transform.position + new Vector3(0.5f, 0, 0),
            transform.rotation.eulerAngles,
            transform.localScale,
            null,
            null,
            tutorialObjectData.isLocked,
            tutorialObjectData.useGravity,
            tutorialObjectData.holdableByPlayer,
            tutorialObjectData.phaseThrough,
            true,
            true
        ));
    }

    void EnableButtons(TutorialObjectDto tutorialObjectData)
    {
        createTaskButton.interactable = string.IsNullOrEmpty(tutorialObjectData.taskId);
        createTargetAreaButton.interactable = !string.IsNullOrEmpty(tutorialObjectData.taskId);
        toggleTargetAreasButton.interactable = !string.IsNullOrEmpty(tutorialObjectData.taskId);
    }

    private void SetGrabInteractableOptions(TutorialObjectDto tutorialObjectData)
    {
        grabInteractable.isLocked = tutorialObjectData.isLocked;
        grabInteractable.useGravity = tutorialObjectData.useGravity;
        grabInteractable.phaseThrough = tutorialObjectData.phaseThrough;
        grabInteractable.holdableByPlayer = tutorialObjectData.holdableByPlayer;

        grabInteractable.ResetObject();
    }
    
    public override void ToggleTransformGizmo()
    {
        base.ToggleTransformGizmo();
        TutorialObjectPresenter.ToggleTransformGizmo(transform);
    }

    public void FromData(TutorialObjectDto objData)
    {
        id = objData.id;
        name = objData.name;
        rotationEuler = new Vector3(objData.rotation.x, objData.rotation.y, objData.rotation.z);
        transform.localScale = new Vector3(objData.scale.x, objData.scale.y, objData.scale.z);
    }
}
