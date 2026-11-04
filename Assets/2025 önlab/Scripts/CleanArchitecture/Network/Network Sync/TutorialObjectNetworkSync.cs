using System.Linq;
using Mirror;
using UnityEngine;

public class TutorialObjectNetworkSync : NetworkBehaviour
{
    public static TutorialObjectNetworkSync Instance;
    TutorialObjectPresenter tutorialObjectPresenter;
    public static bool suppressNetworkEvents = false;

    public override void OnStartClient()
    {
        base.OnStartClient();
        Instance = this;
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        Instance = this;
    }

    void Start()
    {
        tutorialObjectPresenter = AppInit.Instance.TutorialObjectPresenter;

        tutorialObjectPresenter.AddListenerOnLockedChanged(OnTutorialObjectLockedChanged);
        tutorialObjectPresenter.AddListenerOnGravityChanged(OnGravityChanged);
        tutorialObjectPresenter.AddListenerOnPhaseThroughChanged(OnPhaseThroughChanged);
        tutorialObjectPresenter.AddListenerOnHoldableChanged(OnHoldableChanged);
        tutorialObjectPresenter.AddListenerOnIsConvexChanged(OnIsConvexChanged);
        tutorialObjectPresenter.AddListenerOnProportionalScaleChanged(OnProportionalScaleChanged);
        tutorialObjectPresenter.AddListenerOnDeleted(OnTutorialObjectDeleted);
        tutorialObjectPresenter.AddListenerOnTutorialObjectNameChanged(OnTutorialObjectNameChanged);
        tutorialObjectPresenter.AddListenerOnTutorialObjectTagChanged(OnTutorialObjectTagChanged);
    }

    //Commands
    [Command(requiresAuthority = false)]
    public void CmdCreateObject
    (
        Vector3 position,
        Vector3 rotation,
        Vector3 scale,
        Vector3 childScale,
        string name,
        bool isLocked,
        bool useGravity,
        CoopTaskPlayerType holdableByPlayer,
        bool phaseThrough,
        bool isConvex,
        bool proportionalScale,
        bool isCustomObjectPrefab,
        string prefabId
    )
    {
        var objData = new TutorialObjectDto
        (
            MongoIdGenerator.Generate(),
            null,
            name,
            position,
            rotation,
            scale,
            childScale,
            null,
            null,
            isLocked,
            useGravity,
            holdableByPlayer,
            phaseThrough,
            isConvex,
            proportionalScale,
            isCustomObjectPrefab,
            prefabId,
            true,
            true
        );
        tutorialObjectPresenter.AddObject(objData);
        ObjectManager.Instance.CreateNewObject(objData, objData.childScale);
    }

    [Command(requiresAuthority = false)]
    public void CmdToggleTutorialObjectLocked(string objectId)
    {
        tutorialObjectPresenter.ToggleTutorialObjectLocked(objectId);
    }

    [Command(requiresAuthority = false)]
    public void CmdToggleGravity(string objectId)
    {
        tutorialObjectPresenter.ToggleGravity(objectId);
    }

    [Command(requiresAuthority = false)]
    public void CmdTogglePhaseThrough(string objectId)
    {
        tutorialObjectPresenter.TogglePhaseThrough(objectId);
    }

    [Command(requiresAuthority = false)]
    public void CmdToggleHoldableByPlayer(string objectId, CoopTaskPlayerType playerType)
    {
        tutorialObjectPresenter.ToggleHoldableByPlayer(objectId, playerType);
    }

    [Command(requiresAuthority = false)]
    public void CmdToggleIsConvex(string objectId)
    {
        tutorialObjectPresenter.ToggleIsConvex(objectId);
    }

    [Command(requiresAuthority = false)]
    public void CmdToggleProportionalScale(string objectId)
    {
        tutorialObjectPresenter.ToggleProportionalScale(objectId);
    }

    [Command(requiresAuthority = false)]
    public void CmdSetTutorialObjectTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale)
    {
        RpcSetTutorialObjectTransform(objectId, position, rotation, scale, childScale);
    }

    [Command(requiresAuthority = false)]
    public void CmdDeleteTutorialObject(string objectId)
    {
        tutorialObjectPresenter.RemoveTutorialObject(objectId);
    }

    [Command(requiresAuthority = false)]
    public void CmdCreateTask(string newtaskId, string id, string tutorialId, string objectName)
    {
        RpcCreateTask(newtaskId, id, tutorialId, objectName);
    }

    [Command(requiresAuthority = false)]
    public void CmdSetTutorialObjectName(string objectId, string value)
    {
        tutorialObjectPresenter.SetTutorialObjectName(objectId, value);
    }

    [Command(requiresAuthority = false)]
    public void CmdSetTutorialObjectTag(string objectId, string value)
    {
        tutorialObjectPresenter.SetTutorialObjectTag(objectId, value);
    }

    //ClientRpcs
    [ClientRpc]
    public void RpcTutorialObjectLockedChanged(string objectId, bool isLocked)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialObjectPresenter.SetTutorialObjectLocked(objectId, isLocked);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcGravityChanged(string objectId, bool useGravity)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialObjectPresenter.SetGravity(objectId, useGravity);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcPhaseThroughChanged(string objectId, bool phaseThrough)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialObjectPresenter.SetPhaseThrough(objectId, phaseThrough);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcHoldableChanged(string objectId, CoopTaskPlayerType holdableByPlayer)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialObjectPresenter.SetHoldableByPlayer(objectId, holdableByPlayer);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcIsConvexChanged(string objectId, bool isConvex)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialObjectPresenter.SetIsConvex(objectId, isConvex);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcProportionalScaleChanged(string objectId, bool proportionalScale)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialObjectPresenter.SetProportionalScale(objectId, proportionalScale);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcSetTutorialObjectTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale)
    {
        tutorialObjectPresenter.SetTutorialObjectTransform(objectId, position, rotation, scale, childScale);
    }

    [ClientRpc]
    void RpcTutorialObjectDeleted(string objectId)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        if (objectId == null)
        {
            var tutorialObjects = tutorialObjectPresenter.GetAllTutorialObjects();
            foreach (var obj in tutorialObjects.ToList())
            {
                tutorialObjectPresenter.RemoveTutorialObject(obj.id);
            }
        } else
        {
            tutorialObjectPresenter.RemoveTutorialObject(objectId);
        }

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    void RpcCreateTask(string newtaskId, string id, string tutorialId, string objectName)
    {
        tutorialObjectPresenter.SetTaskId(newtaskId, id);
        AppInit.Instance.TutorialTaskPresenter.CreateTutorialTask(newtaskId, id, tutorialId, objectName);
    }

    [ClientRpc]
    public void RpcSetTutorialObjectName(string objectId, string value)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialObjectPresenter.SetTutorialObjectName(objectId, value);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcSetTutorialObjectTag(string objectId, string value)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialObjectPresenter.SetTutorialObjectTag(objectId, value);

        suppressNetworkEvents = false;
    }

    //Event handlers
    void OnTutorialObjectLockedChanged(LockedChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        RpcTutorialObjectLockedChanged(args.objectId, args.isLocked);
    }
    
    void OnGravityChanged(GravityChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        RpcGravityChanged(args.objectId, args.useGravity);
    }

    void OnPhaseThroughChanged(PhaseThroughChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        RpcPhaseThroughChanged(args.objectId, args.phaseThrough);
    }

    void OnHoldableChanged(HoldableChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        RpcHoldableChanged(args.objectId, args.holdableByPlayer);
    }

    void OnIsConvexChanged(IsConvexChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        RpcIsConvexChanged(args.objectId, args.isConvex);
    }

    void OnProportionalScaleChanged(ProportionalScaleChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        RpcProportionalScaleChanged(args.objectId, args.proportionalScale);
    }

    void OnTutorialObjectDeleted(TutorialObjectDeletedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        RpcTutorialObjectDeleted(args.objectId);
    }

    void OnTutorialObjectNameChanged(TutorialObjectNameChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetTutorialObjectName(args.objectId, args.newName);
    }

    void OnTutorialObjectTagChanged(TutorialObjectTagChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetTutorialObjectTag(args.objectId, args.newTag);
    }

    public override void OnStopClient()
    {
        base.OnStopClient();
        Unsubscribe();
    }

    public override void OnStopServer()
    {
        base.OnStopServer();
        Unsubscribe();
    }

    private void OnDestroy()
    {
        Unsubscribe();

        if (Instance == this)
            Instance = null;
    }

    private void Unsubscribe()
    {
        if (tutorialObjectPresenter == null)
            return;


        tutorialObjectPresenter.RemoveListenerOnLockedChanged(OnTutorialObjectLockedChanged);
        tutorialObjectPresenter.RemoveListenerOnGravityChanged(OnGravityChanged);
        tutorialObjectPresenter.RemoveListenerOnPhaseThroughChanged(OnPhaseThroughChanged);
        tutorialObjectPresenter.RemoveListenerOnHoldableChanged(OnHoldableChanged);
        tutorialObjectPresenter.RemoveListenerOnIsConvexChanged(OnIsConvexChanged);
        tutorialObjectPresenter.RemoveListenerOnProportionalScaleChanged(OnProportionalScaleChanged);
        tutorialObjectPresenter.RemoveListenerOnDeleted(OnTutorialObjectDeleted);
        tutorialObjectPresenter.RemoveListenerOnTutorialObjectNameChanged(OnTutorialObjectNameChanged);
        tutorialObjectPresenter.RemoveListenerOnTutorialObjectTagChanged(OnTutorialObjectTagChanged);
    }
}
