using Mirror;
using UnityEngine;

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
    public TutorialPresenter Presenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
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

    public async void StartTutorialPlayMode()
    {
        Presenter.SetTutorialMode(TutorialMode.Play);
        SelectTransformGizmo.Instance.DisableRuntimeTransformGameObj();
        ObjectManager.Instance.ClearAllObjects();

        NetworkManager.singleton.ServerChangeScene("TutorialPlayMode");
    }
    /*
    public bool IsInTutorialPlayMode
    {
        get
        {
            return Presenter.GetTutorialMode() == TutorialMode.Play;
        }
    }
    */
}