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

    public void TaskDone(string taskId)
    {
        TutorialNetworkSync.CmdChangeActiveTask(taskId);
    }

    public async void StartTutorialPlayMode()
    {
        Presenter.SetTutorialMode(TutorialMode.Play);
        SelectTransformGizmo.Instance.DisableRuntimeTransformGameObj();
        ObjectManager.Instance.ClearAllObjects();

        NetworkManager.singleton.ServerChangeScene("TutorialPlayMode");
    }
}