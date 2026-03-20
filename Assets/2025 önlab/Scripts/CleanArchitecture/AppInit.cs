using UnityEngine;

public class AppInit : MonoBehaviour
{
    public static AppInit Instance { get; private set; }

    public TutorialObjectPresenter TutorialObjectPresenter { get; private set; }
    public TargetAreaPresenter TargetAreaPresenter { get; private set; }

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Initialize();
    }

    public void Initialize()
    {
        //Repositories
        var tutorialObjectRepository = new Repository<TutorialObjectData>();
        var targetAreaRepository = new Repository<TargetAreaData>();
        var tutorialTaskRepository = new Repository<TutorialTaskData>();
        var tutorialRepository = new Repository<TutorialData>();

        //Services
        var newTutorialObjectService = new TutorialObjectService(tutorialObjectRepository);
        var newInteractiveObjectService = new InteractiveObjectService(tutorialObjectRepository, targetAreaRepository);
        var newTargetAreaService = new TargetAreaService(targetAreaRepository);

        //Usecases
        var newToggleGravityUsecase = new ToggleGravityUsecase(newTutorialObjectService);
        var newPhaseThroughUsecase = new TogglePhaseThroughUsecase(newTutorialObjectService);
        var newSelectInteractiveObjectUsecase = new SelectInteractiveObjectUsecase(newInteractiveObjectService);
        var newAddTutorialObjectUsecase = new AddTutorialObjectUsecase(newTutorialObjectService);
        var newAddTargetAreaUsecase = new AddTargetAreaUsecase(newTargetAreaService);
        var newRemoveTargetAreaUsecase = new RemoveTargetAreaUsecase(newTargetAreaService);
        var newToggleTutorialObjectLockedUsecase = new ToggleTutorialObjectLockedUsecase(newTutorialObjectService);
        var newToggleTargetAreaLockedUsecase = new ToggleTargetAreaLockedUsecase(newTargetAreaService);
        var newRemoveTutorialObjectUsecase = new RemoveTutorialObjectUsecase(newTutorialObjectService);
        var newToggleHoldableByUserUsecase = new ToggleHoldableByUserUsecase(newTutorialObjectService);

        //Presenters
        GameObject tutorialObjectPresenterObj = new GameObject("TutorialObjectActionPresenter");
        TutorialObjectPresenter = tutorialObjectPresenterObj.AddComponent<TutorialObjectPresenter>();
        TutorialObjectPresenter.SetUsecases(
            newToggleGravityUsecase,
            newPhaseThroughUsecase,
            newSelectInteractiveObjectUsecase,
            newAddTutorialObjectUsecase,
            newToggleTutorialObjectLockedUsecase,
            newRemoveTutorialObjectUsecase,
            newToggleHoldableByUserUsecase
        );
        GameObject targetAreaPresenterObj = new GameObject("TargetAreaActionPresenter");
        TargetAreaPresenter = targetAreaPresenterObj.AddComponent<TargetAreaPresenter>();
        TargetAreaPresenter.SetUsecases(
            newSelectInteractiveObjectUsecase,
            newAddTargetAreaUsecase,
            newRemoveTargetAreaUsecase,
            newToggleTargetAreaLockedUsecase
        );
    }
}