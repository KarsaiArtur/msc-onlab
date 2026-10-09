using System;
using System.Linq;
using UnityEngine;

public class SaveTutorialUsecase
{
    public event Action<TutorialSaveRequestedEventArgs> OnTutorialSaveRequested;
    public event Action<TutorialSavedEventArgs> OnTutorialSaved;
    private readonly ITutorialService _service;
    private readonly ITutorialTaskService _tutorialTaskService;
    private readonly ITutorialObjectService _tutorialObjectService;
    private readonly ITargetAreaService _targetAreaService;
    private readonly IInteractiveObjectService _interactiveObjectService;
    public SaveTutorialUsecase
    (
        ITutorialService service,
        ITutorialTaskService tutorialTaskService,
        ITutorialObjectService tutorialObjectService,
        ITargetAreaService targetAreaService,
        IInteractiveObjectService interactiveObjectService
    )
    {
        _service = service;
        _tutorialTaskService = tutorialTaskService;
        _tutorialObjectService = tutorialObjectService;
        _targetAreaService = targetAreaService;
        _interactiveObjectService = interactiveObjectService;
    }

    public void SaveTutorialRequested()
    {
        var selectedInteractiveObjectDto = _interactiveObjectService.GetSelectedTutorialObject();
        if (selectedInteractiveObjectDto == null)
        {
            SaveTutorial();
            return;
        }
        OnTutorialSaveRequested?.Invoke(new TutorialSaveRequestedEventArgs(selectedInteractiveObjectDto));
    }

    public void SaveTutorial(SaveInteractiveObjectChildScaleDto saveDto = null)
    {
        var objects = _tutorialObjectService.GetAllTutorialObjects();
        var tasks = _tutorialTaskService.GetAllTutorialTasks();
        var targetAreas = _targetAreaService.GetAllTargetAreas();
        var deletedTutorialObjects = _tutorialObjectService.GetDeletedTutorialObjects();
        var deletedTutorialTasks = _tutorialTaskService.GetDeletedTutorialTasks();
        var deletedTargetAreas = _targetAreaService.GetDeletedTargetAreas();
        var deletedListsData = new DeletedListsData
        {
            deletedTutorialObjectIds = deletedTutorialObjects.Select(obj => obj.id).ToList(),
            deletedTutorialTaskIds = deletedTutorialTasks.Select(obj => obj.id).ToList(),
            deletedTargetAreaIds = deletedTargetAreas.Select(obj => obj.id).ToList()
        };

        if (saveDto != null)
        {
            if (saveDto.isTargetArea)
            {
                var targetArea = targetAreas.Find(x => x.id == saveDto.id);
                if (targetArea != null)
                {
                    targetArea.childScale = saveDto.childScale;
                    targetArea.position = saveDto.position;
                    targetArea.rotation = saveDto.rotation;
                }
            }
            else
            {
                var tutorialObject = objects.Find(x => x.id == saveDto.id);
                if (tutorialObject != null)
                {
                    tutorialObject.childScale = saveDto.childScale;
                    tutorialObject.position = saveDto.position;
                    tutorialObject.rotation = saveDto.rotation;
                }
            }
        }
        var savedTutorial = _service.SaveTutorial(objects, tasks, targetAreas, deletedListsData);

        OnTutorialSaved?.Invoke(new TutorialSavedEventArgs(savedTutorial));
    }
    
    public void OnChange(Action<TutorialSaveRequestedEventArgs> listener)
    {
        OnTutorialSaveRequested += listener;
    }
    
    public void OnSaved(Action<TutorialSavedEventArgs> listener)
    {
        OnTutorialSaved += listener;
    }

    public void RemoveListener(Action<TutorialSaveRequestedEventArgs> listener)
    {
        OnTutorialSaveRequested -= listener;
    }

    public void RemoveSavedListener(Action<TutorialSavedEventArgs> listener)
    {
        OnTutorialSaved -= listener;
    }
}