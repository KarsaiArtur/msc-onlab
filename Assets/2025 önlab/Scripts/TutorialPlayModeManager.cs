using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialPlayModeManager : NetworkBehaviour
{
    static private TutorialPlayModeManager instance;
    static public TutorialPlayModeManager Instance
    {
        get
        {
            return instance;
        }
    }
    public TutorialTaskPresenter TutorialTaskPresenter
    {
        get
        {
            return AppInit.Instance.TutorialTaskPresenter;
        }
    }
    public TargetAreaPresenter TargetAreaPresenter
    {
        get
        {
            return AppInit.Instance.TargetAreaPresenter;
        }
    }
    public TutorialPresenter Presenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }
    public TutorialNetworkSync TutorialNetworkSync
    {
        get
        {
            return TutorialNetworkSync.Instance;
        }
    }
    public TutorialObjectNetworkSync TutorialTaskNetworkSync
    {
        get
        {
            return TutorialObjectNetworkSync.Instance;
        }
    }

    public bool IsInTutorialPlayMode
    {
        get
        {
            return Presenter.GetTutorialMode() == TutorialMode.Play;
        }
    }
    
    void Start()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        //TargetAreaPresenter.AddListenerOnStartingObjectsInsideChanged(OnStartingObjectsInsideChanged);
        //TargetAreaPresenter.AddListenerOnObjectsInsideChanged(OnObjectsInsideChanged);
        //TargetAreaPresenter.AddListenerOnActiveTargetAreasChanged(OnActiveTargetAreasChanged);
        //TutorialTaskPresenter.AddListenerOnActiveTaskChanged(OnActiveTaskChanged);
    }
    /*
    public void OnStartingObjectsInsideChanged(ObjectsInsideChangedEventArgs args)
    {
        if (!isServer)
            return;

        TutorialNetworkSync.CmdSetStartingObjectsInside(args.objectsInside, args.taskId);
    }
    
    public void OnObjectsInsideChanged(ObjectsInsideChangedEventArgs args)
    {
        if (!isServer)
            return;

        if (args.activeChanged)
        {
            TutorialTaskPresenter.CheckTaskCompletion(args.objectsInside);
        }
    }
    
    public void OnActiveTaskChanged(ActiveTaskChangedEventArgs args)
    {
        if (args.taskId != null && isServer)
        {
            TutorialNetworkSync.CmdSetActiveTargetAreas(args.taskId, args.detectMode);
            //TargetAreaPresenter.SetActiveTargetAreas(args.taskId, args.detectMode);
            //TargetAreaPresenter.ChangeObjectsInside("init", 0, null, null);
        }
    }
    
    public void OnActiveTargetAreasChanged(ActiveTargetAreasChangedEventArgs args)
    {
        if (!isServer)
            return;

        TargetAreaPresenter.ChangeObjectsInside("init", 0, null, null);
    }
    */
    public void TaskDone()
    {
        //TutorialTaskPresenter.ChangeActiveTask();
        TutorialNetworkSync.CmdChangeActiveTask();
    }

    public async void StartTutorialPlayMode()
    {
        ObjectManager.Instance.ClearAllObjects();

        SceneManager.sceneLoaded += OnTutorialPlayModeLoaded;
        NetworkManager.singleton.ServerChangeScene("TutorialPlayMode");
    }
    
    public async void OnTutorialPlayModeLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "TutorialPlayMode")
        {
            await WaitForMirrorReady();
            SceneManager.sceneLoaded -= OnTutorialPlayModeLoaded;

            //todoartur: SpawnPointManager.Instance.SetPositions(Camera.main.transform.localPosition, loadedTutorial.spawnPosition);

            var selectedTutorial = Presenter.GetSelectedTutorial();
            TutorialNetworkSync.LoadTutorial(selectedTutorial.id);
            TutorialNetworkSync.ChangeTutorialMode(TutorialMode.Play);
            //TutorialTaskPresenter.ChangeActiveTask();
            TutorialNetworkSync.CmdChangeActiveTask();
            //Presenter.LoadTutorial(loadedTutorial.id);
        }
    }

    private async System.Threading.Tasks.Task WaitForMirrorReady()
    {
        while
        (
            !NetworkClient.ready ||
            NetworkClient.localPlayer == null ||
            TutorialNetworkSync.Instance == null ||
            Camera.main == null
        )
        {
            await System.Threading.Tasks.Task.Yield();
        }

        await System.Threading.Tasks.Task.Yield();
    }

    public void ExitTutorial()
    {
        Presenter.SetTutorialMode(TutorialMode.Hub);
        SceneManager.LoadScene("TutorialMakerHub");
        SpawnPointManager.Instance.SetPositions(Camera.main.transform.localPosition, new Vector3Data(Vector3.zero));

        TutorialTaskPresenter.ClearTutorialTasks();
        ObjectManager.Instance.ClearAllObjects();
    }
}