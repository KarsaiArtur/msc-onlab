
public class TutorialService : ITutorialService
{
    Tutorial tutorial;
    private Repository<TutorialTaskDto> _tutorialTaskRepository;
    private Repository<TutorialTaskDto> _deletedTutorialTasksRepository;
    private Repository<TutorialObjectDto> _tutorialObjectsRepository;
    private Repository<TutorialObjectDto> _deletedTutorialObjectsRepository;
    private Repository<TargetAreaDto> _targetAreasRepository;
    private Repository<TargetAreaDto> _deletedTargetAreasRepository;

    public TutorialService(
        Repository<TutorialTaskDto> _tutorialTaskRepository,
        Repository<TutorialTaskDto> _deletedTutorialTasksRepository,
        Repository<TutorialTaskDto> _tutorialObjectsRepository,
        Repository<TutorialTaskDto> _deletedTutorialObjectsRepository,
        Repository<TargetAreaDto> _targetAreasRepository,
        Repository<TargetAreaDto> _deletedTargetAreasRepository
    )
    {
        _tutorialTaskRepository = _tutorialTaskRepository;
        _deletedTutorialTasksRepository = _deletedTutorialTasksRepository;
        _tutorialObjectsRepository = _tutorialObjectsRepository;
        _deletedTutorialObjectsRepository = _deletedTutorialObjectsRepository;
        _targetAreasRepository = _targetAreasRepository;
        _deletedTargetAreasRepository = _deletedTargetAreasRepository;
    }

    public void SaveTutorial()
    {
        throw new System.NotImplementedException();
    }
}