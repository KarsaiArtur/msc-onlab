using Mirror;
using UnityEngine;
using UnityEngine.UIElements;

public class TutorialObjectNetworkSync : NetworkBehaviour
{
    public static TutorialObjectNetworkSync Instance;
    TutorialObjectPresenter tutorialObjectPresenter;
    TargetAreaPresenter targetAreaPresenter;
    public static bool suppressNetworkEvents = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        tutorialObjectPresenter = AppInit.Instance.TutorialObjectPresenter;
        targetAreaPresenter = AppInit.Instance.TargetAreaPresenter;

        tutorialObjectPresenter.AddListenerOnLockedChanged(OnTutorialObjectLockedChanged);
        targetAreaPresenter.AddListenerOnLockedChanged(OnTargetAreaLockedChanged);
        tutorialObjectPresenter.AddListenerOnGravityChanged(OnGravityChanged);
        tutorialObjectPresenter.AddListenerOnPhaseThroughChanged(OnPhaseThroughChanged);
        tutorialObjectPresenter.AddListenerOnHoldableChanged(OnHoldableChanged);
        tutorialObjectPresenter.AddListenerOnDeleted(OnTutorialObjectDeleted);
        targetAreaPresenter.AddListenerOnDeleted(OnTargetAreaDeleted);
    }

    //Commands
    [Command(requiresAuthority = false)]
    public void CmdCreateObject
    (
        string prefabName,
        Vector3 position,
        Vector3 rotation,
        Vector3 scale,
        Vector3 childScale,
        string name,
        bool isLocked,
        bool useGravity,
        bool holdableByPlayer,
        bool phaseThrough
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
            true,
            true
        );
        ObjectManager.Instance.CreateNewObject(prefabName, objData);
    }

    [Command(requiresAuthority = false)]
    public void CmdCreateTargetArea(string objectId, string id, string tutorialId, Vector3 position, string taskId)
    {
        var objData = new TargetAreaDto
        (
            id,
            tutorialId,
            new Vector3(position.x + 0.5f, position.y, position.z),
            Quaternion.identity.eulerAngles,
            Vector3.one,
            Vector3.zero,
            taskId,
            "",
            false,
            false,
            true,
            true
        );
        ObjectManager.Instance.CreateTargetAreaFromData(objData);

        RpcCreateTargetArea(objectId);
    }

    [Command(requiresAuthority = false)]
    public void CmdToggleTutorialObjectLocked(string objectId)
    {
        tutorialObjectPresenter.ToggleTutorialObjectLocked(objectId);
    }

    [Command(requiresAuthority = false)]
    public void CmdToggleTargetAreaLocked(string objectId)
    {
        targetAreaPresenter.ToggleTargetAreaLocked(objectId);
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
    public void CmdToggleHoldableByPlayer(string objectId)
    {
        tutorialObjectPresenter.ToggleHoldableByPlayer(objectId);
    }

    [Command(requiresAuthority = false)]
    public void CmdSetTutorialObjectTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale)
    {
        RpcSetTutorialObjectTransform(objectId, position, rotation, scale, childScale);
    }

    [Command(requiresAuthority = false)]
    public void CmdSetTargetAreaTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale)
    {
        Debug.Log("cmd scale: " + transform.localScale + " child: " + childScale);
        RpcSetTargetAreaTransform(objectId, position, rotation, scale, childScale);
    }

    [Command(requiresAuthority = false)]
    public void CmdDeleteTutorialObject(string objectId)
    {
        tutorialObjectPresenter.RemoveTutorialObject(objectId);
    }

    [Command(requiresAuthority = false)]
    public void CmdDeleteTargetArea(string objectId)
    {
        targetAreaPresenter.RemoveTargetArea(objectId);
    }

    [Command(requiresAuthority = false)]
    public void CmdCreateTask(string newtaskId, string id, string tutorialId)
    {
        RpcCreateTask(newtaskId, id, tutorialId);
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
    public void RpcTargetAreaLockedChanged(string objectId, bool isLocked)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        targetAreaPresenter.SetTargetAreaLocked(objectId, isLocked);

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
    public void RpcHoldableChanged(string objectId, bool holdableByPlayer)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialObjectPresenter.SetHoldableByPlayer(objectId, holdableByPlayer);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcSetTutorialObjectTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale)
    {
        tutorialObjectPresenter.SetTutorialObjectTransform(objectId, position, rotation, scale, childScale);
    }

    [ClientRpc]
    public void RpcSetTargetAreaTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale)
    {
        Debug.Log("Rpc scale: " + transform.localScale + " child: " + childScale);
        targetAreaPresenter.SetTargetAreaTransform(objectId, position, rotation, scale, childScale);
    }

    [ClientRpc]
    void RpcTutorialObjectDeleted(string objectId)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialObjectPresenter.RemoveTutorialObject(objectId);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    void RpcTargetAreaDeleted(string objectId)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        targetAreaPresenter.RemoveTargetArea(objectId);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    void RpcCreateTask(string newtaskId, string id, string tutorialId)
    {
        tutorialObjectPresenter.SetTaskId(newtaskId, id);
        AppInit.Instance.TutorialTaskPresenter.CreateTutorialTask(newtaskId, id, tutorialId);
    }

    [ClientRpc]
    void RpcCreateTargetArea(string objectId)
    {
        var tutorialObject = tutorialObjectPresenter.GetTutorialObjectById(objectId);
        tutorialObjectPresenter.SetTargetAreas(objectId, tutorialObject.showTargetAreas);
    }

    //Event handlers
    void OnTutorialObjectLockedChanged(LockedChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcTutorialObjectLockedChanged(args.objectId, args.isLocked);
    }
    
    void OnTargetAreaLockedChanged(LockedChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcTargetAreaLockedChanged(args.objectId, args.isLocked);
    }

    void OnGravityChanged(GravityChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;
        RpcGravityChanged(args.objectId, args.useGravity);
    }

    void OnPhaseThroughChanged(PhaseThroughChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;
        RpcPhaseThroughChanged(args.objectId, args.phaseThrough);
    }

    void OnHoldableChanged(HoldableChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;
        RpcHoldableChanged(args.objectId, args.holdableByPlayer);
    }

    void OnTutorialObjectDeleted(TutorialObjectDeletedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;
        RpcTutorialObjectDeleted(args.objectId);
    }

    void OnTargetAreaDeleted(TargetAreaDeletedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;
        RpcTargetAreaDeleted(args.objectId);
    }
}
