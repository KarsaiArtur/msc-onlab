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
        Presenter.SetTutorialMode(TutorialMode.Play);
        SelectTransformGizmo.Instance.DisableRuntimeTransformGameObj();
        ObjectManager.Instance.ClearAllObjects();

        NetworkManager.singleton.ServerChangeScene("TutorialPlayMode");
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