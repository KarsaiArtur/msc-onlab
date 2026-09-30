using Mirror;
using System.Collections.Generic;
using UnityEngine;

public class TargetAreaNetworkSync : NetworkBehaviour
{
    public static TargetAreaNetworkSync Instance;
    TargetAreaPresenter targetAreaPresenter;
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
        targetAreaPresenter = AppInit.Instance.TargetAreaPresenter;
        tutorialObjectPresenter = AppInit.Instance.TutorialObjectPresenter;

        targetAreaPresenter.AddListenerOnLockedChanged(OnTargetAreaLockedChanged);
        targetAreaPresenter.AddListenerOnVisibleChanged(OnTargetAreaVisibleChanged);
        targetAreaPresenter.AddListenerOnDeleted(OnTargetAreaDeleted);
        targetAreaPresenter.AddListenerOnStartingObjectsInsideChanged(OnStartingObjectsInsideChanged);
        targetAreaPresenter.AddListenerOnObjectsInsideChanged(OnObjectsInsideChanged);
    }

    //Commands
    [Command(requiresAuthority = false)]
    public void CmdCreateTargetArea(string objectId, string id, string tutorialId, Vector3 position, Vector3 childScale, string taskId, string customObjectId, bool isCustomObjectPrefab)
    {
        var targetAreaDto = new TargetAreaDto
        (
            id,
            tutorialId,
            new Vector3(position.x + 0.5f, position.y, position.z),
            Quaternion.identity.eulerAngles,
            Vector3.one,
            childScale,
            taskId,
            "",
            false,
            false,
            isCustomObjectPrefab,
            customObjectId,
            false,
            true
        );
        targetAreaPresenter.AddTargetArea(targetAreaDto);
        ObjectManager.Instance.CreateTargetAreaFromData(targetAreaDto, null);

        RpcCreateTargetArea(objectId);
    }

    [Command(requiresAuthority = false)]
    public void CmdToggleTargetAreaLocked(string objectId)
    {
        targetAreaPresenter.ToggleTargetAreaLocked(objectId);
    }

    [Command(requiresAuthority = false)]
    public void CmdToggleTargetAreaVisible(string objectId)
    {
        targetAreaPresenter.ToggleTargetAreaVisible(objectId);
    }

    [Command(requiresAuthority = false)]
    public void CmdSetTargetAreaTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale)
    {
        RpcSetTargetAreaTransform(objectId, position, rotation, scale, childScale);
    }

    [Command(requiresAuthority = false)]
    public void CmdDeleteTargetArea(string objectId)
    {
        targetAreaPresenter.RemoveTargetArea(objectId);
    }

    [Command(requiresAuthority = false)]
    public void CmdSetStartingObjectsInside(string objectId)
    {
        targetAreaPresenter.SetStartingObjectsInside(objectId);
    }

    [Command(requiresAuthority = false)]
    public void CmdSetStartingObjectsInsideForAll()
    {
        targetAreaPresenter.SetStartingObjectsInsideForAll();
    }

    //ClientRpcs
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
    public void RpcTargetAreaVisibleChanged(string objectId, bool isVisible)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        targetAreaPresenter.SetTargetAreaVisible(objectId, isVisible);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcSetTargetAreaTransform(string objectId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale)
    {
        targetAreaPresenter.SetTargetAreaTransform(objectId, position, rotation, scale, childScale);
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
    void RpcCreateTargetArea(string objectId)
    {
        var tutorialObject = tutorialObjectPresenter.GetTutorialObjectById(objectId);
        tutorialObjectPresenter.SetTargetAreas(objectId, tutorialObject.showTargetAreas);
    }

    [ClientRpc]
    void RpcStartingObjectsInsideChanged(string objectId, HashSet<string> objectsInside)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        targetAreaPresenter.SetObjectsInside(objectId, objectsInside, true);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    void RpcObjectsInsideChanged(string objectId, HashSet<string> objectsInside)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        targetAreaPresenter.SetObjectsInside(objectId, objectsInside, false);

        suppressNetworkEvents = false;
    }

    //Event handlers
    void OnTargetAreaLockedChanged(LockedChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcTargetAreaLockedChanged(args.objectId, args.isLocked);
    }
    
    void OnTargetAreaVisibleChanged(VisibleChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcTargetAreaVisibleChanged(args.objectId, args.isVisible);
    }

    void OnTargetAreaDeleted(TargetAreaDeletedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        RpcTargetAreaDeleted(args.objectId);
    }

    void OnStartingObjectsInsideChanged(ObjectsInsideChangedEventArgs args)
    {
        if (suppressNetworkEvents || args.objectId == null)
            return;

        RpcStartingObjectsInsideChanged(args.objectId, args.objectsInside);
    }

    void OnObjectsInsideChanged(ObjectsInsideChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcObjectsInsideChanged(args.objectId, args.objectsInside);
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
        if (targetAreaPresenter == null)
            return;

        targetAreaPresenter.RemoveListenerOnLockedChanged(OnTargetAreaLockedChanged);
        targetAreaPresenter.RemoveListenerOnVisibleChanged(OnTargetAreaVisibleChanged);
        targetAreaPresenter.RemoveListenerOnStartingObjectsInsideChanged(OnStartingObjectsInsideChanged);
        targetAreaPresenter.RemoveListenerOnObjectsInsideChanged(OnObjectsInsideChanged);
        targetAreaPresenter.RemoveListenerOnDeleted(OnTargetAreaDeleted);
    }
}
