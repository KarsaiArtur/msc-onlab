using System.Collections.Generic;
using Mirror;
using UnityEngine;
using UnityEngine.UIElements;

public class TutorialNetworkSync : NetworkBehaviour
{
    public static TutorialNetworkSync Instance;
    TutorialPresenter tutorialPresenter;
    TutorialObjectPresenter tutorialObjectPresenter;
    TargetAreaPresenter targetAreaPresenter;
    TutorialTaskPresenter tutorialTaskPresenter;
    public static bool suppressNetworkEvents = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        tutorialPresenter = AppInit.Instance.TutorialPresenter;
        tutorialObjectPresenter = AppInit.Instance.TutorialObjectPresenter;
        targetAreaPresenter = AppInit.Instance.TargetAreaPresenter;
        tutorialTaskPresenter = AppInit.Instance.TutorialTaskPresenter;

        tutorialPresenter.AddListenerOnTutorialLoaded(OnTutorialLoaded);
    }

    public void LoadTutorial(string tutorialId)
    {
        tutorialPresenter.LoadTutorial(tutorialId);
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

    //Event handlers
    void OnTutorialLoaded(TutorialLoadedEventArgs args)
    {
        if (suppressNetworkEvents)
            return;

        RpcTutorialLoaded(args.tutorial, args.tutorialObjects, args.targetAreas, args.tutorialTasks);
    }
}
