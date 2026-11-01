using Mirror;
using System.Linq;
using UnityEngine;

public class TutorialTimeNetworkSync : NetworkBehaviour
{
    public static TutorialTimeNetworkSync Instance;
    TutorialTimePresenter tutorialTimePresenter;
    TutorialTaskPresenter tutorialTaskPresenter;
    TutorialPresenter tutorialPresenter;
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
        tutorialTimePresenter = AppInit.Instance.TutorialTimePresenter;
        tutorialTaskPresenter = AppInit.Instance.TutorialTaskPresenter;
        tutorialPresenter = AppInit.Instance.TutorialPresenter;

        tutorialTimePresenter.AddListenerOnTutorialTimerStarted(OnTutorialTimerStarted);
        tutorialTimePresenter.AddListenerOnTaskTimeSaved(OnTaskTimeSaved);
        tutorialTaskPresenter.AddListenerOnActiveTaskChanged(OnActiveTaskChanged);
    }

    //Commands
    [Command(requiresAuthority = false)]
    public void CmdStartTimer(TutorialTimeDto tutorialTime, bool isCoop)
    {
        tutorialTimePresenter.StartTimer(tutorialTime, isCoop);
    }

    [Command(requiresAuthority = false)]
    public void CmdUploadTime()
    {
        if (tutorialPresenter.GetTutorial().isUploaded)
            tutorialTimePresenter.UploadTime();
    }
    
    //ClientRpcs
    [ClientRpc]
    public void RpcSetStartTime(TutorialTimeDto tutorialTime)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialTimePresenter.SetStartTime(tutorialTime);

        suppressNetworkEvents = false;
    }
    
    [ClientRpc]
    public void RpcAddTaskTime(TaskTimeDto taskTime, double timeInSeconds)
    {
        if (isServer)
            return;

        suppressNetworkEvents = true;

        tutorialTimePresenter.AddTaskTime(taskTime, timeInSeconds);

        suppressNetworkEvents = false;
    }
    
    //Event handlers
    void OnTutorialTimerStarted(TutorialTimeDto tutorialTime)
    {
        if (suppressNetworkEvents)
            return;

        RpcSetStartTime(tutorialTime);
    }
    
    void OnTaskTimeSaved(TaskTimeSavedEventArgs args)
    {
        if (suppressNetworkEvents || args == null)
            return;

        RpcAddTaskTime(args.taskTime, args.timeInSeconds);
    }
    
    void OnActiveTaskChanged(ActiveTaskChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        if (args.taskIds == null || !args.taskIds.Any())
            CmdUploadTime();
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
        if (tutorialTimePresenter == null)
            return;

        tutorialTimePresenter.RemoveListenerOnTutorialTimerStarted(OnTutorialTimerStarted);
        tutorialTimePresenter.RemoveListenerOnTaskTimeSaved(OnTaskTimeSaved);
        tutorialTaskPresenter.RemoveListenerOnActiveTaskChanged(OnActiveTaskChanged);
    }
}
