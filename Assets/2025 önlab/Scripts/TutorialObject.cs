using Mirror;
using System;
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
    public TutorialObjectNetworkSync TutorialObjectNetworkSync
    {
        get
        {
            return TutorialObjectNetworkSync.Instance;
        }
    }
    public TutorialNetworkSync TutorialNetworkSync
    {
        get
        {
            return TutorialNetworkSync.Instance;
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
    [SerializeField] Button toggleUseGravityButton;
    [SerializeField] Button toggleIsConvexButton;
    [SerializeField] Image togglePhaseThroughImage;
    [SerializeField] GameObject toggleHoldableByPlayerOneButton;
    [SerializeField] GameObject toggleHoldableByPlayerTwoButton;
    [SerializeField] Image toggleHoldableByPlayerOneImage;
    [SerializeField] Image toggleHoldableByPlayerTwoImage;
    [SerializeField] Image toggleGravityImage;
    [SerializeField] Image toggleIsConvexImage;
    [SerializeField] Image toggleTargetAreasImage;

    void Start()
    {
        base.Start();
    }

    public void SetPresenter()
    {
        TutorialObjectPresenter.AddListenerOnGravityChanged(OnGravityChanged);
        TutorialObjectPresenter.AddListenerOnPhaseThroughChanged(OnPhaseTroughChanged);
        TutorialObjectPresenter.AddListenerOnSelectedChanged(OnSelectedChanged);
        TutorialObjectPresenter.AddListenerOnLockedChanged(OnLockedChanged);
        TutorialObjectPresenter.AddListenerOnDeleted(OnDeleted);
        TutorialObjectPresenter.AddListenerOnHoldableChanged(OnHoldableChanged);
        TutorialObjectPresenter.AddListenerOnIsConvexChanged(OnIsConvexChanged);
        TutorialObjectPresenter.AddListenerOnProportionalScaleChanged(OnTransformGizmoProportionalScaleChanged);
        TutorialObjectPresenter.AddListenerOnTargetAreaToggled(OnTargetAreaToggled);
        TutorialObjectPresenter.AddListenerOnTransformChanged(OnTransformChanged);
        TutorialTaskPresenter.AddListenerOnRemoved(OnTutorialTaskRemoved);
        TutorialTaskPresenter.AddListenerOnAdded(OnTaskAdded);
        TutorialObjectPresenter.AddListenerOnObjectsCleared(OnDeleted);
        TutorialPresenter.AddListenerOnTutorialSaveRequested(OnTutorialSaveRequested);
        TutorialPresenter.AddListenerOnIsCoopChanged(OnIsCoopChanged);
        TutorialPresenter.AddListenerOnTutorialSet(OnTutorialSet);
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
        TutorialObjectPresenter.RemoveListenerOnIsConvexChanged(OnIsConvexChanged);
        TutorialObjectPresenter.RemoveListenerOnProportionalScaleChanged(OnTransformGizmoProportionalScaleChanged);
        TutorialObjectPresenter.RemoveListenerOnTargetAreaToggled(OnTargetAreaToggled);
        TutorialObjectPresenter.RemoveListenerOnTransformChanged(OnTransformChanged);
        TutorialTaskPresenter.RemoveListenerOnRemoved(OnTutorialTaskRemoved);
        TutorialTaskPresenter.RemoveListenerOnAdded(OnTaskAdded);
        TutorialObjectPresenter.RemoveListenerOnObjectsCleared(OnDeleted);
        TutorialPresenter.RemoveListenerOnTutorialSaveRequested(OnTutorialSaveRequested);
        TutorialPresenter.RemoveListenerOnIsCoopChanged(OnIsCoopChanged);
        TutorialPresenter.RemoveListenerOnTutorialSet(OnTutorialSet);
    }

    protected override void Init()
    {
        base.Init();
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

    void OnIsCoopChanged(bool isCoop)
    {
        SetHoldableByPlayerButtons(TutorialObjectPresenter.GetTutorialObjectById(id).holdableByPlayer, isCoop);
    }

    void SetHoldableByPlayerButtons(CoopTaskPlayerType holdableByPlayer, bool isCoop)
    {
        if (isCoop)
        {
            toggleHoldableByPlayerTwoButton.SetActive(true);
            toggleHoldableByPlayerOneImage.color = holdableByPlayer == CoopTaskPlayerType.PLAYER_ONE || holdableByPlayer == CoopTaskPlayerType.BOTH ? Color.green : Color.red;
            toggleHoldableByPlayerTwoImage.color = holdableByPlayer == CoopTaskPlayerType.PLAYER_TWO || holdableByPlayer == CoopTaskPlayerType.BOTH ? Color.green : Color.red;
        }
        else
        {
            toggleHoldableByPlayerTwoButton.SetActive(false);
            toggleHoldableByPlayerOneImage.color = holdableByPlayer == CoopTaskPlayerType.PLAYER_ONE || holdableByPlayer == CoopTaskPlayerType.BOTH ? Color.green : Color.red;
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
        TutorialObjectNetworkSync.CmdToggleGravity(id);
    }

    private void OnGravityChanged(GravityChangedEventArgs args)
    {
        if (args.objectId == id)
        {
            if (args.useGravity && toggleIsConvexImage != null)
            {
                TutorialObjectPresenter.SetIsConvex(id, true);
            }
            EnableButtons(TutorialObjectPresenter.GetTutorialObjectById(id));
            grabInteractable.useGravity = args.useGravity;
            toggleGravityImage.color = args.useGravity ? Color.green : Color.red;
        }
    }

    public void TogglePhaseThrough()
    {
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
        SelectTransformGizmo.Instance.DisableRuntimeTransformGameObj();
        TutorialObjectNetworkSync.CmdToggleTutorialObjectLocked(id);
    }

    public override void OnLockedChanged(LockedChangedEventArgs args)
    {
        if (args.objectId == id)
        {
            EnableButtons(TutorialObjectPresenter.GetTutorialObjectById(id));

            base.OnLockedChanged(args);
        }
    }

    public override void DeleteObject()
    {
        base.DeleteObject();
        TutorialObjectNetworkSync.CmdDeleteTutorialObject(id);
    }

    public void OnDeleted(TutorialObjectDeletedEventArgs args)
    {
        if ((args.objectId != id && args.objectId != null))
            return;
        
        TutorialTaskPresenter.RemoveTutorialTaskByObjectId(id);  

        RemoveListeners();

        if (isServer && this != null)
        {
            NetworkServer.Destroy(gameObject);
        }
    }

    public void ToggleHoldableByPlayerOne()
    {
        TutorialObjectNetworkSync.CmdToggleHoldableByPlayer(id, CoopTaskPlayerType.PLAYER_ONE);
    }

    public void ToggleHoldableByPlayerTwo()
    {
        TutorialObjectNetworkSync.CmdToggleHoldableByPlayer(id, CoopTaskPlayerType.PLAYER_TWO);
    }

    public void OnHoldableChanged(HoldableChangedEventArgs args)
    {
        if (args.objectId == id)
        {
            SetHoldableByPlayerButtons(args.holdableByPlayer, TutorialPresenter.GetTutorial().isCoop);
        }
    }

    public void ToggleIsConvex()
    {
        TutorialObjectNetworkSync.CmdToggleIsConvex(id);
    }

    public void OnIsConvexChanged(IsConvexChangedEventArgs args)
    {
        if (args.objectId == id)
        {
            if (!args.isConvex)
            {
                TutorialObjectPresenter.SetGravity(id, false);
            }
            EnableButtons(TutorialObjectPresenter.GetTutorialObjectById(id));
            grabInteractable.isConvex = args.isConvex;
            toggleIsConvexImage.color = args.isConvex ? Color.green : Color.red;
            grabInteractable.ResetObject();
        }
    }

    public void CreateTargetArea()
    {
        var tutorialObjectData = TutorialObjectPresenter.GetTutorialObjectById(id);
        if (!tutorialObjectData.showTargetAreas)
            ToggleTargetAreas();

        var tutorialId = TutorialPresenter.GetTutorial().id;
        var childScale = CalculateChildScale(childGameObject.transform.localScale);

        TargetAreaNetworkSync.CmdCreateTargetArea(id, MongoIdGenerator.Generate(), tutorialId, transform.position, childScale, tutorialObjectData.taskId, "", false);
    }

    public void CreateCustomTargetArea()
    {
        var tutorialObjectData = TutorialObjectPresenter.GetTutorialObjectById(id);
        if (!tutorialObjectData.showTargetAreas)
            ToggleTargetAreas();
            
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

        TutorialObjectNetworkSync.CmdCreateTask(newtaskId, id, tutorialId, name);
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
            tutorialObjectData.isConvex,
            tutorialObjectData.proportionalScale,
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
        toggleTransformGizmoButton.interactable = !tutorialObjectData.isLocked;

        if (toggleUseGravityButton != null)
        {
            toggleUseGravityButton.interactable = tutorialObjectData.isConvex;
            toggleIsConvexButton.interactable = !tutorialObjectData.useGravity;
        }
    }

    private void SetGrabInteractableOptions(TutorialObjectDto tutorialObjectData)
    {
        grabInteractable.isLocked = tutorialObjectData.isLocked;
        grabInteractable.useGravity = tutorialObjectData.useGravity;
        grabInteractable.phaseThrough = tutorialObjectData.phaseThrough;
        grabInteractable.holdableByPlayer = tutorialObjectData.holdableByPlayer;
        grabInteractable.isConvex = tutorialObjectData.isConvex;

        grabInteractable.ResetObject();
    }

    public override void ToggleTransformGizmoProportionalScale()
    {
        TutorialObjectNetworkSync.CmdToggleProportionalScale(id);
    }

    public override void OnTransformGizmoProportionalScaleChanged(ProportionalScaleChangedEventArgs args)
    {
        if (args.objectId == id)
        {
            base.OnTransformGizmoProportionalScaleChanged(args);
            toggleProportionalScaleImage.color = args.proportionalScale ? Color.green : Color.red;

            if (isGizmoEnabled)
            {
                GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>().SetProportionalScale(args.proportionalScale);
            }
        }
    }

    public override void ToggleTransformGizmo()
    {
        base.ToggleTransformGizmo();
        TutorialObjectPresenter.ToggleTransformGizmo(transform);

        if (isGizmoEnabled)
        {
            var proportionalScale = TutorialObjectPresenter.GetProportionalScale(id);
            GameObject.FindGameObjectWithTag("SelectTransformGizmo").GetComponent<SelectTransformGizmo>().SetProportionalScale(proportionalScale);
        }
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        SetPresenter();
    }

    public void FromData(TutorialObjectDto objData)
    {
        id = objData.id;
        name = objData.name;
        transform.localScale = new Vector3(objData.scale.x, objData.scale.y, objData.scale.z);
        if (objData.childScale?.ToVector3() != Vector3.zero && childGameObject != null)
            childGameObject.transform.localScale = objData.childScale.ToVector3();
    }

    void OnTutorialSet(TutorialSetEventArgs args)
    {
        SetHoldableByPlayerButtons(TutorialObjectPresenter.GetTutorialObjectById(id).holdableByPlayer, TutorialPresenter.GetTutorial().isCoop);
    }

    [ClientRpc]
    public void RpcInitPrefab(TutorialObjectDto tutorialObjectDto)
    {
        EnableButtons(tutorialObjectDto);

        toggleLockImage.color = tutorialObjectDto.isLocked ? Color.green : Color.red;
        toggleGravityImage.color = tutorialObjectDto.useGravity ? Color.green : Color.red;
        togglePhaseThroughImage.color = tutorialObjectDto.phaseThrough ? Color.green : Color.red;
        if (TutorialPresenter.GetTutorial() != null)
        {
            SetHoldableByPlayerButtons(tutorialObjectDto.holdableByPlayer, TutorialPresenter.GetTutorial().isCoop);
        }
        if (toggleIsConvexImage != null)
        {
            toggleIsConvexImage.color = tutorialObjectDto.isConvex ? Color.green : Color.red;
        }

        grabInteractable = GetComponent<ObjectGrabInteractable>();
        SetGrabInteractableOptions(tutorialObjectDto);

        childGameObject.transform.localScale = new Vector3(tutorialObjectDto.childScale.x, tutorialObjectDto.childScale.y, tutorialObjectDto.childScale.z);
        if (TutorialPresenter.GetTutorialMode() == TutorialMode.Play)
        {
            grabInteractable.trackRotation = true;
        }
    }

    public override void InitCustom()
    {
        var tutorialObjectDto = TutorialObjectPresenter.GetTutorialObjectById(id);
        transform.rotation = Quaternion.Euler(tutorialObjectDto.rotation.x, tutorialObjectDto.rotation.y, tutorialObjectDto.rotation.z);
        grabInteractable.yRotation = tutorialObjectDto.rotation.y;

        EnableButtons(tutorialObjectDto);

        toggleLockImage.color = tutorialObjectDto.isLocked ? Color.green : Color.red;
        toggleGravityImage.color = tutorialObjectDto.useGravity ? Color.green : Color.red;
        togglePhaseThroughImage.color = tutorialObjectDto.phaseThrough ? Color.green : Color.red;
        if (TutorialPresenter.GetTutorial() != null)
        {
            SetHoldableByPlayerButtons(tutorialObjectDto.holdableByPlayer, TutorialPresenter.GetTutorial().isCoop);
        }
        if (toggleIsConvexImage != null)
        {
            toggleIsConvexImage.color = tutorialObjectDto.isConvex ? Color.green : Color.red;
        }

        grabInteractable = GetComponent<ObjectGrabInteractable>();
        grabInteractable._meshCollider = GetComponentInChildren<MeshCollider>();
        SetGrabInteractableOptions(tutorialObjectDto);
        if (TutorialPresenter.GetTutorialMode() == TutorialMode.Play)
        {
            grabInteractable.trackRotation = true;
        }
    }
}
