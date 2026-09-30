using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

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
        Debug.Log($"TutorialNetworkSync OnStartClient netId={netId}");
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
        targetAreaPresenter.AddListenerOnStartingObjectsInsideChanged(OnStartingObjectsInsideChanged);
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
    public void CmdSetStartingObjectsInside(int startingObjectsInside, string taskId)
    {
        RpcSetStartingObjectsInside(startingObjectsInside, taskId);
    }

    [Command(requiresAuthority = false)]
    public void CmdChangeObjectsInside(string objectId, int number, string objectTag, TutorialObjectDto tutorialObjectData)
    {
        targetAreaPresenter.ChangeObjectsInside(objectId, number, objectTag, tutorialObjectData);
    }

    [Command(requiresAuthority = false)]
    public void CmdCheckTaskCompletion(int objectsInside)
    {
        tutorialTaskPresenter.CheckTaskCompletion(objectsInside);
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
        Debug.Log("RpcTutorialLoaded called");
        if (isServer)
            return;

        Debug.Log("RpcTutorialLoaded2");
        suppressNetworkEvents = true;

        tutorialPresenter.SetTutorial(tutorial);
        tutorialObjectPresenter.AddObjects(tutorialObjects);
        targetAreaPresenter.AddTargetAreas(targetAreas);
        tutorialTaskPresenter.AddTutorialTasks(tutorialTasks);

        suppressNetworkEvents = false;
    }

    [ClientRpc]
    public void RpcSetStartingObjectsInside(int startingObjectsInside, string taskId)
    {
        tutorialTaskPresenter.SetStartingObjectsInside(startingObjectsInside, taskId);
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

    [ClientRpc]
    public void RpcResetXROrigin()
    {
        StartCoroutine(ResetXROrigin());
    }

    private IEnumerator ResetXROrigin()
    {
        yield return null;

        var xRRig = GameObject.FindGameObjectWithTag("XRRig");
        var mainCameraPos = xRRig.GetComponentInChildren<Camera>().transform.position;
        var newPos = Vector3.zero - mainCameraPos + Vector3.zero;
        xRRig.transform.position = new Vector3(newPos.x, 0, newPos.z);

        var leftControllerParent = GameObject.FindGameObjectWithTag("LeftControllerRoot").transform.parent;
        var rightControllerParent = GameObject.FindGameObjectWithTag("RightControllerRoot").transform.parent;

        if (tutorialPresenter.GetTutorialMode() == TutorialMode.Play)
        {
            leftControllerParent.GetComponentInChildren<XRDirectInteractor>().gameObject.SetActive(true);
            rightControllerParent.GetComponentInChildren<XRDirectInteractor>().gameObject.SetActive(true);
        }
        else
        {
            leftControllerParent.GetComponentInChildren<XRDirectInteractor>().gameObject.SetActive(false);
            rightControllerParent.GetComponentInChildren<XRDirectInteractor>().gameObject.SetActive(false);
        }
    }

    //Event handlers
    void OnTutorialLoaded(TutorialLoadedEventArgs args)
    {
        Debug.Log("TutorialNetworkSync: OnTutorialLoaded called");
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

    public void OnStartingObjectsInsideChanged(ObjectsInsideChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer || args.objectId == null)
            return;

        CmdSetStartingObjectsInside(args.objectsInside.Count, args.taskId);
    }

    public void OnObjectsInsideChanged(ObjectsInsideChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        if (args.activeChanged)
        {
            CmdCheckTaskCompletion(args.objectsInside.Count);
        }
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
        CmdSetActiveTargetAreas(args.taskId, args.detectMode);
    }

    public void OnActiveTargetAreasChanged(ActiveTargetAreasChangedEventArgs args)
    {
        if (suppressNetworkEvents || !isServer)
            return;

        CmdChangeObjectsInside("init", 0, null, null);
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
