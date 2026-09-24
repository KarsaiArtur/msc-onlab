using Mirror;
using System;
using System.Threading.Tasks;
using UnityEngine;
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
    public TargetAreaPresenter TargetAreaPresenter
    {
        get
        {
            return AppInit.Instance.TargetAreaPresenter;
        }
    }
    public TutorialObjectNetworkSync TutorialObjectNetworkSync
    {
        get
        {
            return TutorialObjectNetworkSync.Instance;
        }
    }
    public TargetAreaNetworkSync TargetAreaNetworkSync
    {
        get
        {
            return TargetAreaNetworkSync.Instance;
        }
    }
    [SerializeField] Button createTaskButton;
    [SerializeField] Button createTargetAreaButton;
    [SerializeField] Button createCustomTargetAreaButton;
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
        TutorialObjectPresenter.AddListenerOnTransformChanged(OnTransformChanged);
        TutorialTaskPresenter.AddListenerOnRemoved(OnTutorialTaskRemoved);
        TutorialTaskPresenter.AddListenerOnAdded(OnTaskAdded);
        TutorialObjectPresenter.AddListenerOnObjectsCleared(OnDeleted);
        TutorialPresenter.AddListenerOnTutorialSaveRequested(OnTutorialSaveRequested);
    }

    private void RemoveListeners()
    {
        if (TutorialObjectPresenter == null)
            return;
        
        TutorialObjectPresenter.RemoveListenerOnSelectedChanged(OnSelectedChanged);
        TutorialObjectPresenter.RemoveListenerOnDeleted(OnDeleted);
        TutorialObjectPresenter.RemoveListenerOnLockedChanged(OnLockedChanged);
        TutorialObjectPresenter.RemoveListenerOnGravityChanged(OnGravityChanged);
        TutorialObjectPresenter.RemoveListenerOnPhaseThroughChanged(OnPhaseTroughChanged);
        TutorialObjectPresenter.RemoveListenerOnHoldableChanged(OnHoldableChanged);
        TutorialObjectPresenter.RemoveListenerOnTargetAreaToggled(OnTargetAreaToggled);
        TutorialObjectPresenter.RemoveListenerOnTransformChanged(OnTransformChanged);
        TutorialTaskPresenter.RemoveListenerOnRemoved(OnTutorialTaskRemoved);
        TutorialTaskPresenter.RemoveListenerOnAdded(OnTaskAdded);
        TutorialObjectPresenter.RemoveListenerOnObjectsCleared(OnDeleted);
        TutorialPresenter.RemoveListenerOnTutorialSaveRequested(OnTutorialSaveRequested);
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

    public void OnTutorialSaveRequested(TutorialSaveRequestedEventArgs args)
    {
        if (!args.interactiveObject.isTargetArea && args.interactiveObject.id == id)
        {
            var childScale = childGameObject.transform.localScale;
            TutorialPresenter.SaveTutorial(new SaveInteractiveObjectChildScaleDto
            {
                id = id,
                isTargetArea = false,
                position = new Vector3Data(transform.position),
                rotation = new Vector3Data(transform.rotation.eulerAngles),
                childScale = new Vector3Data(CalculateChildScale(childScale)),
            });
        }
    }

    private void OnTutorialTaskRemoved(TutorialTaskRemovedEventArgs args)
    {
        if (args.tutorialObjectId == id)
        {
            var tutorialObjectData = TutorialObjectPresenter.GetTutorialObjectById(id);
            if (tutorialObjectData == null)
                return;
                
            TutorialObjectPresenter.SetTaskId("", id);
            EnableButtons(tutorialObjectData);
            toggleTargetAreasImage.color = Color.red;
        }
    }

    public void ToggleGravity()
    {
        //TutorialObjectPresenter.ToggleGravity();
        TutorialObjectNetworkSync.CmdToggleGravity(id);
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
        //TutorialObjectPresenter.TogglePhaseThrough();
        TutorialObjectNetworkSync.CmdTogglePhaseThrough(id);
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

    public override void SetTransform(Vector3 childScale)
    {
        TutorialObjectNetworkSync.CmdSetTutorialObjectTransform(id, transform.position, transform.rotation.eulerAngles, transform.localScale, childScale);
    }

    public void ToggleLocked()
    {
        //TutorialObjectPresenter.ToggleTutorialObjectLocked();
        TutorialObjectNetworkSync.CmdToggleTutorialObjectLocked(id);
    }

    public override void DeleteObject()
    {
        base.DeleteObject();
        TutorialObjectNetworkSync.CmdDeleteTutorialObject(id);

        //TutorialObjectPresenter.RemoveTutorialObject(id);
    }

    public void OnDeleted(TutorialObjectDeletedEventArgs args)
    {
        if (args.objectId != id && args.objectId != null)
            return;
        
        TutorialTaskPresenter.RemoveTutorialTaskByObjectId(id);  

        RemoveListeners();

        if (isServer)
        {
            NetworkServer.Destroy(gameObject);
        }
    }

    public void ToggleHoldableByPlayer()
    {
        //TutorialObjectPresenter.ToggleHoldableByPlayer();
        TutorialObjectNetworkSync.CmdToggleHoldableByPlayer(id);
    }

    public void OnHoldableChanged(HoldableChangedEventArgs args)
    {
        if (args.objectId == id)
        {
            grabInteractable.holdableByPlayer = args.holdableByPlayer;
            toggleHoldableByPlayerImage.color = args.holdableByPlayer ? Color.green : Color.red;
        }
    }

    public void CreateTargetArea()
    {
        var tutorialObjectData = TutorialObjectPresenter.GetTutorialObjectById(id);
        var tutorialId = TutorialPresenter.GetTutorial().id;
        var childScale = CalculateChildScale(childGameObject.transform.localScale);

        TargetAreaNetworkSync.CmdCreateTargetArea(id, MongoIdGenerator.Generate(), tutorialId, transform.position, childScale, tutorialObjectData.taskId, "", false);

        if (!tutorialObjectData.showTargetAreas)
        {
            ToggleTargetAreas();
        }
    }

    public void CreateCustomTargetArea()
    {
        var tutorialObjectData = TutorialObjectPresenter.GetTutorialObjectById(id);
        var tutorialId = TutorialPresenter.GetTutorial().id;
        var childScale = CalculateChildScale(childGameObject.transform.localScale);

        TargetAreaNetworkSync.CmdCreateTargetArea(
            id,
            MongoIdGenerator.Generate(),
            tutorialId,
            transform.position,
            childScale,
            tutorialObjectData.taskId,
            tutorialObjectData.prefabId,
            tutorialObjectData.isCustomObjectPrefab
        );

        if (!tutorialObjectData.showTargetAreas)
            ToggleTargetAreas();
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

        TutorialObjectNetworkSync.CmdCreateTask(newtaskId, id, tutorialId);

        //TutorialObjectPresenter.SetTaskId(newtaskId);
        //AppInit.Instance.TutorialTaskPresenter.CreateTutorialTask(newtaskId, id, tutorialId);
    }

    public void OnTaskAdded(EventArgs args)
    {
        EnableButtons(TutorialObjectPresenter.GetTutorialObjectById(id));
    }

    public void DuplicateTutorialObject()
    {
        var tutorialObjectData = TutorialObjectPresenter.GetTutorialObjectById(id);

        var childScale = CalculateChildScale(childGameObject.transform.localScale);

        TutorialObjectNetworkSync.CmdCreateObject
        (
            transform.position + new Vector3(0.5f, 0, 0),
            transform.rotation.eulerAngles,
            transform.localScale,
            childScale,
            name + "_Copy",
            tutorialObjectData.isLocked,
            tutorialObjectData.useGravity,
            tutorialObjectData.holdableByPlayer,
            tutorialObjectData.phaseThrough,
            tutorialObjectData.isCustomObjectPrefab,
            tutorialObjectData.prefabId
        );
    }

    void EnableButtons(TutorialObjectDto tutorialObjectData)
    {
        createTaskButton.interactable = string.IsNullOrEmpty(tutorialObjectData.taskId);
        createTargetAreaButton.interactable = !string.IsNullOrEmpty(tutorialObjectData.taskId);
        createCustomTargetAreaButton.interactable = !string.IsNullOrEmpty(tutorialObjectData.taskId);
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

    public override void OnStartClient()
    {
        base.OnStartClient();

        SetPresenter();
    }

    /*[SyncVar]
    public TutorialObjectDto dto;

    public override void OnStartClient()
    {
        Debug.Log(dto + " " + dto.id);
        SetPresenter();
        TutorialObjectPresenter.AddObject(dto);
    }*/

    public void FromData(TutorialObjectDto objData)
    {
        //dto = objData;
        id = objData.id;
        name = objData.name;
        rotationEuler = new Vector3(objData.rotation.x, objData.rotation.y, objData.rotation.z);
        transform.localScale = new Vector3(objData.scale.x, objData.scale.y, objData.scale.z);
        if (objData.childScale?.ToVector3() != Vector3.zero && childGameObject != null)
            childGameObject.transform.localScale = objData.childScale.ToVector3();
    }
}
