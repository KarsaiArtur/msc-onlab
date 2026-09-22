using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Rendering.GPUSort;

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

        TargetAreaPresenter.AddListenerOnActiveTargetAreasChanged(OnActiveTargetAreasChanged);
        TargetAreaPresenter.AddListenerOnObjectsInsideChanged(OnObjectsInsideChanged);
        TutorialTaskPresenter.AddListenerOnActiveTaskChanged(OnActiveTaskChanged);
    }
    
    public void OnActiveTargetAreasChanged(ActiveTargetAreasChangedEventArgs args)
    {
        //TutorialTaskPresenter.SetStartingObjectsInside(args.startingObjectsInside);
        TutorialNetworkSync.CmdSetStartingObjectsInside(args.startingObjectsInside);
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
            TargetAreaPresenter.ChangeObjectsInside("init", 0, null, null);
        }
    }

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

            //todo: SpawnPointManager.Instance.SetPositions(Camera.main.transform.localPosition, loadedTutorial.spawnPosition);

            var selectedTutorial = Presenter.GetSelectedTutorial();
            TutorialNetworkSync.LoadTutorial(selectedTutorial.id);
            TutorialNetworkSync.ChangeTutorialMode(TutorialMode.Play);
            TutorialTaskPresenter.ChangeActiveTask();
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

    //********************************************************************************

    //public IHTutorial currentTutorial;
    //public List<IHTask> incompletedTasks;
    //public ObservableValue<bool> isCurrentTaskCompleted = new ObservableValue<bool>(false);
    //public ObservableValue<bool> isTutorialCompleted = new ObservableValue<bool>(false);

    /*public void TaskDone()
    {
        if (currentTutorial != null && 0 < incompletedTasks.Count)
        {
            incompletedTasks.RemoveAt(0);
            isCurrentTaskCompleted.Value = false;
            if (0 == incompletedTasks.Count)
            {
                isTutorialCompleted.Value = true;
            }
            else
            {
                //SubscribeToTargetAreaEvents();
                //ProgressChanged(this, EventArgs.Empty);
            }
        }
    }*/

    /*public void InitTargetAreas()
    {
        StartCoroutine(InitTargetAreasDelay());
    }

    public IEnumerator InitTargetAreasDelay()
    {
        yield return new WaitForSeconds(1f);
        SubscribeToTargetAreaEvents();
        foreach (var targetArea in ObjectManager.Instance.GetAllTargetAreas())
        {
            targetArea.startingObjectsInside = targetArea.objectsInside;
        }
    }*/
    
    /*public bool IsCompleted(IHTask task)
    {
        return !incompletedTasks.Any((t) => t.id == task.id);
    }*/

    /*public int CurrentTaskIndex()
    {
        return currentTutorial.tasks.IndexOf(CurrentTask);
    }*/

    /*public void SubscribeToTargetAreaEvents()
    {
        foreach (var targetArea in ObjectManager.Instance.GetAllTargetAreas())
        {
            targetArea.ResetTargetNumber();

            if (targetArea.taskId == CurrentTask.id)
                targetArea.TargetNumberChanged += ProgressChanged;
        }
    }*/

    /*public IHTask CurrentTask
    {
        get
        {
            if (incompletedTasks.Count == 0)
                return null;
            return incompletedTasks.First();
        }
    }

    public IHTask GetTaskByID(string id)
    {
        return currentTutorial.tasks.Find(t => t.id == id);
    }*/

    /*void ProgressChanged(object sender, EventArgs e)
    {
        if (CurrentTask == null)
            return;
            
        int targetNumber = 0;
        if (CurrentTask.objectDetectMode == ObjectDetectMode.PUT_IN_OBJECTS)
        {
            foreach (var targetArea in ObjectManager.Instance.GetAllTargetAreas())
            {
                if (targetArea.taskId == CurrentTask.id)
                    targetNumber += targetArea.objectsInside;
            }
        }
        else if (CurrentTask.objectDetectMode == ObjectDetectMode.TAKE_AWAY_OBJECTS)
        {
            int startingObjects = 0;
            foreach (var targetArea in ObjectManager.Instance.GetAllTargetAreas())
            {
                if (targetArea.taskId == CurrentTask.id)
                {
                    startingObjects += targetArea.startingObjectsInside;
                    targetNumber += targetArea.objectsInside;
                }
            }
            if (CurrentTask.detectMode == DetectMode.DETECT_OBJECTS)
                targetNumber = startingObjects - targetNumber;
        }

        if (targetNumber == CurrentTask.targetNumber)
        {
            isCurrentTaskCompleted.Value = true;
        }
        else if (isCurrentTaskCompleted.Value)
        {
            isCurrentTaskCompleted.Value = false;
        }
    }*/

    /*public void AddCurrentTaskCompletedChangedAction(UnityAction<bool> action)
    {
        isCurrentTaskCompleted.RemoveAllListeners();
        isCurrentTaskCompleted.Changed += action;
    }

    public void AddTutorialCompletedChangedAction(UnityAction<bool> action)
    {
        isTutorialCompleted.RemoveAllListeners();
        isTutorialCompleted.Changed += action;
    }*/
}
