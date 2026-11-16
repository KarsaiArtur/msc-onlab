using Mirror;
using System.Collections.Generic;
using UnityEngine;

public class TutorialNetworkSync : NetworkBehaviour
{
    public static TutorialNetworkSync Instance;
    TutorialPresenter tutorialPresenter;
    TutorialObjectPresenter tutorialObjectPresenter;
    TargetAreaPresenter targetAreaPresenter;
    TutorialTaskPresenter tutorialTaskPresenter;
    TutorialTimePresenter tutorialTimePresenter;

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
        tutorialPresenter = AppInit.Instance.TutorialPresenter;
        tutorialObjectPresenter = AppInit.Instance.TutorialObjectPresenter;
        targetAreaPresenter = AppInit.Instance.TargetAreaPresenter;
        tutorialTaskPresenter = AppInit.Instance.TutorialTaskPresenter;
        tutorialTimePresenter = AppInit.Instance.TutorialTimePresenter;

        tutorialPresenter.AddListenerOnTutorialLoaded(OnTutorialLoaded);
        tutorialPresenter.AddListenerOnTutorialModeChanged(OnTutorialModeChanged);
        tutorialPresenter.AddListenerOnSpawnPointChanged(OnSpawnPointChanged);
        tutorialPresenter.AddListenerOnIsCoopChanged(OnIsCoopChanged);
        tutorialPresenter.AddListenerOnIsFinalizedChanged(OnIsFinalizedChanged);
        tutorialPresenter.AddListenerOnTutorialGuidePrepared(OnTutorialGuidePrepared);
        tutorialTaskPresenter.AddListenerOnTaskCompletionChanged(OnTaskCompletionChanged);
        tutorialTaskPresenter.AddListenerOnActiveTaskChanged(OnActiveTaskChanged);
        targetAreaPresenter.AddListenerOnActiveTargetAreasChanged(OnActiveTargetAreasChanged);
        targetAreaPresenter.AddListenerOnObjectsInsideChanged(OnObjectsInsideChanged);
    }

    public void LoadTutorial(string tutorialId)
    {
        tutorialPresenter.LoadTutorial(tutorialId);
    }

    public void ChangeTutorialMode(TutorialMode mode)
    {
        tutorialPresenter.SetTutorialMode(mode);
    }

    //Commands
    [Command(requiresAuthority = false)]
    public void CmdChangeObjectsInside(string targetAreaId, int number, string objectTag, string objectId, TutorialObjectDto tutorialObjectData, string taskId)
    {
        targetAreaPresenter.ChangeObjectsInside(targetAreaId, number, objectTag, objectId, tutorialObjectData, taskId);
    }

    [Command(requiresAuthority = false)]
    public void CmdCheckTaskCompletion(string taskId, int objectsInside)
    {
        tutorialTaskPresenter.CheckTaskCompletion(taskId, objectsInside);
    }

    [Command(requiresAuthority = false)]
    public void CmdSetActiveTargetAreas(List<string> taskIds)
    {
        RpcSetActiveTargetAreas(taskIds);
    }
    
    [Command(requiresAuthority = false)]
    public void CmdChangeActiveTask(string taskId)
    {
        var task = tutorialTaskPresenter.GetTutorialTaskById(taskId);
        tutorialTimePresenter.SaveTaskTime(taskId, task == null ? CoopTaskPlayerType.PLAYER_ONE : task.taskPlayerType);
        tutorialTaskPresenter.ChangeActiveTask(taskId);
    }
    
    [Command(requiresAuthority = false)]
    public void CmdSetSpawnPoint(Vector3 spawnPoint)
    {
        tutorialPresenter.SetSpawnPoint(new Vector3Data(spawnPoint));
    }
    
    [Command(requiresAuthority = false)]
    public void CmdToggleIsCoop()
    {
        tutorialPresenter.ToggleIsCoop();
    }
    
    [Command(requiresAuthority = false)]
    public void CmdToggleIsFinalized()
    {
        tutorialPresenter.ToggleIsFinalized();
    }
    
    [Command(requiresAuthority = false)]
    public void CmdPrepareTutorialGuide()
    {
        tutorialPresenter.PrepareTutorialGuide();
    }

    //ClientRpcs
    [ClientRpc]
    public void RpcTutorialLoaded(TutorialDto tutorial, List<TutorialObjectDto> tutorialObjects, List<TargetAreaDto> targetAreas, List<TutorialTaskDto> tutorialTasks)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialPresenter.SetTutorialAndNotify(tutorial);
        tutorialObjectPresenter.AddObjects(tutorialObjects);
        targetAreaPresenter.AddTargetAreas(targetAreas);
        tutorialTaskPresenter.AddTutorialTasks(tutorialTasks, tutorial.isCoop);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcTutorialModeChanged(TutorialMode mode)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialPresenter.SetTutorialMode(mode);

        suppressNetworkEvents = false; 
    }

    [ClientRpc]
    public void RpcSetTaskCompletion(string taskId, bool isReady, bool isChanged)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialTaskPresenter.SetTaskCompletion(taskId, isReady, isChanged);

        suppressNetworkEvents = false; 
    }

    [ClientRpc]
    public void RpcSetActiveTask(List<string> taskIds, string prevTaskId)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialTaskPresenter.SetActiveTask(taskIds, prevTaskId);

        suppressNetworkEvents = false; 
    }

    [ClientRpc]
    public void RpcSetActiveTargetAreas(List<string> taskIds)
    {
        targetAreaPresenter.SetActiveTargetAreas(taskIds);
    }

    [ClientRpc]
    public void RpcSetSpawnPoint(Vector3Data spawnPoint)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialPresenter.SetSpawnPoint(spawnPoint);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcResetXROrigin()
    {
        tutorialPresenter.ChangeSpawnPosition(Vector3.zero, false, true);
    }

    [ClientRpc]
    public void RpcSetIsCoop(bool isCoop)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialPresenter.SetIsCoop(isCoop);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcSetIsFinalized(bool isFinalized)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialPresenter.SetIsFinalized(isFinalized);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcRefreshRemoteRigVisibility()
    {
        TestPlayer.RefreshAllRemoteRigVisibility();
    }
    
    [ClientRpc]
    public void RpcSetTutorialGuide(string guide)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialPresenter.SetTutorialGuide(guide);

        suppressNetworkEvents = false;
    }

    //Event handlers
    void OnTutorialLoaded(TutorialLoadedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;
        
        RpcTutorialLoaded(args.tutorial, args.tutorialObjects, args.targetAreas, args.tutorialTasks);
    }

    void OnTutorialModeChanged(TutorialModeChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;
        RpcTutorialModeChanged(args.tutorialMode);
    }

    public void OnObjectsInsideChanged(ObjectsInsideChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        if (args.activeChanged)
        {
            CmdCheckTaskCompletion(args.taskId, args.objectsInside.Count);
        }
    }

    void OnTaskCompletionChanged(TaskCompletionChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetTaskCompletion(args.taskId, args.isReady, args.isChanged);
    }

    void OnActiveTaskChanged(ActiveTaskChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        RpcSetActiveTask(args.taskIds, args.prevTaskId);
        CmdSetActiveTargetAreas(args.taskIds);
    }

    public void OnActiveTargetAreasChanged(ActiveTargetAreasChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        foreach(var taskId in args.taskIds)
        {
            CmdChangeObjectsInside("init", 0, null, null, null, taskId);
        }
    }

    public void OnSpawnPointChanged(Vector3Data spawnPoint)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetSpawnPoint(spawnPoint);
    }

    public void OnIsCoopChanged(bool isCoop)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetIsCoop(isCoop);
    }

    public void OnIsFinalizedChanged(bool isFinalized)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetIsFinalized(isFinalized);
    }

    public void OnTutorialGuidePrepared(string guide)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetTutorialGuide(guide);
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

        if (Instance == this) Instance = null;
    }

    private void Unsubscribe()
    {
        if (tutorialPresenter == null)
            return;

        tutorialPresenter.RemoveListenerOnTutorialLoaded(OnTutorialLoaded);
        tutorialPresenter.RemoveListenerOnTutorialModeChanged(OnTutorialModeChanged);
        tutorialPresenter.RemoveListenerOnSpawnPointChanged(OnSpawnPointChanged);
        tutorialPresenter.RemoveListenerOnIsCoopChanged(OnIsCoopChanged);
        tutorialPresenter.RemoveListenerOnIsFinalizedChanged(OnIsFinalizedChanged);
        tutorialPresenter.RemoveListenerOnTutorialGuidePrepared(OnTutorialGuidePrepared);
        tutorialTaskPresenter.RemoveListenerOnTaskCompletionChanged(OnTaskCompletionChanged);
        tutorialTaskPresenter.RemoveListenerOnActiveTaskChanged(OnActiveTaskChanged);
        targetAreaPresenter.RemoveListenerOnActiveTargetAreasChanged(OnActiveTargetAreasChanged);
        targetAreaPresenter.RemoveListenerOnObjectsInsideChanged(OnObjectsInsideChanged);
    }
}
