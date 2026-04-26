public class SaveTutorialUsecase
{
    private readonly ITutorialService _service;
    private readonly ITutorialTaskService _tutorialTaskService;
    private readonly ITutorialObjectService _tutorialObjectService;
    private readonly ITargetAreaService _targetAreaService;
    public SaveTutorialUsecase
    (
        ITutorialService service,
        ITutorialTaskService tutorialTaskService,
        ITutorialObjectService tutorialObjectService,
        ITargetAreaService targetAreaService
    )
    {
        _service = service;
        _tutorialTaskService = tutorialTaskService;
        _tutorialObjectService = tutorialObjectService;
        _targetAreaService = targetAreaService;
    }

    public void SaveTutorial()
    {
        var objects = _tutorialObjectService.GetAllTutorialObjects();
        var tasks = _tutorialTaskService.GetAllTutorialTasks();
        var targetAreas = _targetAreaService.GetAllTargetAreas();
        _service.SaveTutorial(objects, tasks, targetAreas);
    }
}