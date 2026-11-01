using Mirror;
using System.Collections.Generic;

public class TutorialTaskNetworkSync : NetworkBehaviour
{
    public static TutorialTaskNetworkSync Instance;
    TutorialTaskPresenter tutorialTaskPresenter;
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
        tutorialTaskPresenter = AppInit.Instance.TutorialTaskPresenter;

        tutorialTaskPresenter.AddListenerOnDetectModeChanged(OnDetectModeToggled);
        tutorialTaskPresenter.AddListenerOnCollisionDetectModeChanged(OnCollisionDetectModeToggled);
        tutorialTaskPresenter.AddListenerOnTargetNumberChanged(OnTargetNumberChanged);
        tutorialTaskPresenter.AddListenerOnRemoved(OnTutorialTaskRemoved);
        tutorialTaskPresenter.AddListenerOnTutorialTaskNameChanged(OnTutorialTaskNameChanged);
        tutorialTaskPresenter.AddListenerOnTutorialTaskTagChanged(OnTutorialTaskTagChanged);
        tutorialTaskPresenter.AddListenerOnTutorialTaskDescriptionChanged(OnTutorialTaskDescriptionChanged);
        tutorialTaskPresenter.AddListenerOnNextTaskIdsChanged(OnNextTaskIdsChanged);
        tutorialTaskPresenter.AddListenerOnTutorialTaskIsFirstChanged(OnTutorialTaskIsFirstChanged);
    }

    //Commands
    [Command(requiresAuthority = false)]
    public void CmdChangeTargetNumber(string taskId, bool increment)
    {
        tutorialTaskPresenter.ChangeTargetNumber(taskId, increment);
    }
    
    [Command(requiresAuthority = false)]
    public void CmdRemoveTutorialTask(string taskId)
    {
        tutorialTaskPresenter.RemoveTutorialTask(taskId);
    }
    
    [Command(requiresAuthority = false)]
    public void CmdToggleDetectMode(string taskId)
    {
        tutorialTaskPresenter.ToggleDetectMode(taskId);
    }

    [Command(requiresAuthority = false)]
    public void CmdToggleCollisionDetectMode(string taskId)
    {
        tutorialTaskPresenter.ToggleCollisionDetectMode(taskId);
    }
    
    [Command(requiresAuthority = false)]
    public void CmdSetTutorialTaskName(string taskId, string value)
    {
        tutorialTaskPresenter.SetTutorialTaskName(taskId, value);
    }
    
    [Command(requiresAuthority = false)]
    public void CmdSetTutorialTaskTag(string taskId, string value)
    {
        tutorialTaskPresenter.SetTutorialTaskTag(taskId, value);
    }
    
    [Command(requiresAuthority = false)]
    public void CmdSetTutorialTaskDescription(string taskId, string value)
    {
        tutorialTaskPresenter.SetTutorialTaskDescription(taskId, value);
    }
    
    [Command(requiresAuthority = false)]
    public void CmdAddNextTaskId(string taskId, string nextTaskId)
    {
        tutorialTaskPresenter.AddNextTaskId(taskId, nextTaskId);
    }
    
    [Command(requiresAuthority = false)]
    public void CmdRemoveNextTaskId(string taskId, string nextTaskId)
    {
        tutorialTaskPresenter.RemoveNextTaskId(taskId, nextTaskId);
    }
    
    [Command(requiresAuthority = false)]
    public void CmdSetTutorialTaskIsFirst(string taskId, bool isFirst, CoopTaskPlayerType taskPlayerType)
    {
        tutorialTaskPresenter.SetTutorialTaskIsFirst(taskId, isFirst, taskPlayerType);
    }

    //ClientRpcs
    [ClientRpc]
    public void RpcSetTargetNumber(string taskId, int targetNumber)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialTaskPresenter.SetTargetNumber(taskId, targetNumber);

        suppressNetworkEvents = false;
    }
    
    [ClientRpc]
    public void RpcRemoveTutorialTask(string taskId)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialTaskPresenter.RemoveTutorialTask(taskId);

        suppressNetworkEvents = false;
    }
    
    [ClientRpc]
    public void RpcSetDetectMode(string taskId, DetectMode detectMode)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialTaskPresenter.SetDetectMode(taskId, detectMode);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcSetCollisionDetectMode(string taskId, CollisionDetectMode collisionDetectMode)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialTaskPresenter.SetCollisionDetectMode(taskId, collisionDetectMode);

        suppressNetworkEvents = false;
    }
    
    [ClientRpc]
    public void RpcSetTutorialTaskName(string taskId, string value)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialTaskPresenter.SetTutorialTaskName(taskId, value);

        suppressNetworkEvents = false;
    }
    
    [ClientRpc]
    public void RpcSetTutorialTaskTag(string taskId, string value)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialTaskPresenter.SetTutorialTaskTag(taskId, value);

        suppressNetworkEvents = false;
    }
    
    [ClientRpc]
    public void RpcSetTutorialTaskDescription(string taskId, string value)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialTaskPresenter.SetTutorialTaskDescription(taskId, value);

        suppressNetworkEvents = false;
    }
    
    
    [ClientRpc]
    public void RpcSetNextTaskIds(string taskId, HashSet<string> nextTaskIds)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialTaskPresenter.SetNextTaskIds(taskId, nextTaskIds);

        suppressNetworkEvents = false;
    }
    
    
    [ClientRpc]
    public void RpcSetTutorialTaskIsFirst(string taskId, bool isFirst, CoopTaskPlayerType taskPlayerType)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialTaskPresenter.SetTutorialTaskIsFirst(taskId, isFirst, taskPlayerType);

        suppressNetworkEvents = false;
    }
    
    //Event handlers
    void OnTargetNumberChanged(TargetNumberChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetTargetNumber(args.taskId, args.targetNumber);
    }

    void OnTutorialTaskRemoved(TutorialTaskRemovedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        RpcRemoveTutorialTask(args.taskId);
    }

    void OnDetectModeToggled(DetectModeChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetDetectMode(args.taskId, args.detectMode);
    }

    void OnCollisionDetectModeToggled(CollisionDetectModeChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetCollisionDetectMode(args.taskId, args.collisionDetectMode);
    }

    void OnTutorialTaskNameChanged(TutorialTaskNameChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetTutorialTaskName(args.taskId, args.newName);
    }

    void OnTutorialTaskTagChanged(TutorialTaskTagChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetTutorialTaskTag(args.taskId, args.newTag);
    }

    void OnTutorialTaskDescriptionChanged(TutorialTaskDescriptionChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetTutorialTaskDescription(args.taskId, args.newDescription);
    }

    void OnNextTaskIdsChanged(NextTaskIdsChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetNextTaskIds(args.taskId, args.nextTaskIds);
    }

    void OnTutorialTaskIsFirstChanged(TaskIsFirstChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetTutorialTaskIsFirst(args.taskId, args.isFirst, args.taskPlayerType);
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
        if (tutorialTaskPresenter == null)
            return;

        tutorialTaskPresenter.RemoveListenerOnDetectModeChanged(OnDetectModeToggled);
        tutorialTaskPresenter.RemoveListenerOnCollisionDetectModeChanged(OnCollisionDetectModeToggled);
        tutorialTaskPresenter.RemoveListenerOnTargetNumberChanged(OnTargetNumberChanged);
        tutorialTaskPresenter.RemoveListenerOnRemoved(OnTutorialTaskRemoved);
        tutorialTaskPresenter.RemoveListenerOnTutorialTaskNameChanged(OnTutorialTaskNameChanged);
        tutorialTaskPresenter.RemoveListenerOnTutorialTaskTagChanged(OnTutorialTaskTagChanged);
        tutorialTaskPresenter.RemoveListenerOnTutorialTaskDescriptionChanged(OnTutorialTaskDescriptionChanged);
        tutorialTaskPresenter.RemoveListenerOnNextTaskIdsChanged(OnNextTaskIdsChanged);
        tutorialTaskPresenter.RemoveListenerOnTutorialTaskIsFirstChanged(OnTutorialTaskIsFirstChanged);
    }
}
