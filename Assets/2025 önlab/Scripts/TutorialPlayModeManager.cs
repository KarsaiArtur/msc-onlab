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
    }

    public void TaskDone()
    {
        TutorialNetworkSync.CmdChangeActiveTask();
    }

    public async void StartTutorialPlayMode()
    {
        SelectTransformGizmo.Instance.DisableRuntimeTransformGameObj();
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