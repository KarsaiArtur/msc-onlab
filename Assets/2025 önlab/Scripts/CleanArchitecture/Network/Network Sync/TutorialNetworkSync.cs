using Mirror;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.GPUSort;

public class TutorialNetworkSync : NetworkBehaviour
{
    public static TutorialNetworkSync Instance;
    TutorialPresenter tutorialPresenter;
    TutorialObjectPresenter tutorialObjectPresenter;
    TargetAreaPresenter targetAreaPresenter;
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
        tutorialPresenter = AppInit.Instance.TutorialPresenter;
        tutorialObjectPresenter = AppInit.Instance.TutorialObjectPresenter;
        targetAreaPresenter = AppInit.Instance.TargetAreaPresenter;
        tutorialTaskPresenter = AppInit.Instance.TutorialTaskPresenter;

        tutorialPresenter.AddListenerOnTutorialLoaded(OnTutorialLoaded);
        tutorialPresenter.AddListenerOnTutorialModeChanged(OnTutorialModeChanged);
        tutorialTaskPresenter.AddListenerOnTaskCompletionChanged(OnTaskCompletionChanged);
        tutorialTaskPresenter.AddListenerOnActiveTaskChanged(OnActiveTaskChanged);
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
    public void CmdSetStartingObjectsInside(int startingObjectsInside)
    {
        RpcSetStartingObjectsInside(startingObjectsInside);
    }
    
    [Command(requiresAuthority = false)]
    public void CmdSetActiveTargetAreas(string taskId, DetectMode detectMode)
    {
        RpcSetActiveTargetAreas(taskId, detectMode);
    }
    
    [Command(requiresAuthority = false)]
    public void CmdChangeActiveTask()
    {
        tutorialTaskPresenter.ChangeActiveTask();
    }

    //ClientRpcs
    [ClientRpc]
    public void RpcTutorialLoaded(TutorialDto tutorial, List<TutorialObjectDto> tutorialObjects, List<TargetAreaDto> targetAreas, List<TutorialTaskDto> tutorialTasks)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialPresenter.SetTutorial(tutorial);
        tutorialObjectPresenter.AddObjects(tutorialObjects);
        targetAreaPresenter.AddTargetAreas(targetAreas);
        tutorialTaskPresenter.AddTutorialTasks(tutorialTasks);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcSetStartingObjectsInside(int startingObjectsInside)
    {
        tutorialTaskPresenter.SetStartingObjectsInside(startingObjectsInside);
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
    public void RpcSetTaskCompletion(bool isCompleted, bool isChanged)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialTaskPresenter.SetTaskCompletion(isCompleted, isChanged);

        suppressNetworkEvents = false; 
    }

    [ClientRpc]
    public void RpcSetActiveTask(string taskId)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialTaskPresenter.SetActiveTask(taskId);

        suppressNetworkEvents = false; 
    }

    [ClientRpc]
    public void RpcSetActiveTargetAreas(string taskId, DetectMode detectMode)
    {
        targetAreaPresenter.SetActiveTargetAreas(taskId, detectMode);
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

    void OnTaskCompletionChanged(TaskCompletionChangedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetTaskCompletion(args.isCompleted, args.isChanged);
    }

    void OnActiveTaskChanged(ActiveTaskChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        RpcSetActiveTask(args.taskId);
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
    }
}
