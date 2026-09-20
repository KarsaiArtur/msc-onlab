using Mirror;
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
        targetAreaPresenter.AddListenerOnDeleted(OnTargetAreaDeleted);
    }

    //Commands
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
        ObjectManager.Instance.CreateTargetAreaFromData(objData, null);
        targetAreaPresenter.AddTargetArea(objData);

        RpcCreateTargetArea(objectId);
    }

    [Command(requiresAuthority = false)]
    public void CmdToggleTargetAreaLocked(string objectId)
    {
        targetAreaPresenter.ToggleTargetAreaLocked(objectId);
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

    //Event handlers
    void OnTargetAreaLockedChanged(LockedChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;


        RpcTargetAreaLockedChanged(args.objectId, args.isLocked);
    }

    void OnTargetAreaDeleted(TargetAreaDeletedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;
        RpcTargetAreaDeleted(args.objectId);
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
        targetAreaPresenter.RemoveListenerOnDeleted(OnTargetAreaDeleted);
    }
}
