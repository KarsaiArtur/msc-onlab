using System;
using UnityEngine;

public class SaveTutorialUsecase
{
    public event Action<TutorialSaveRequestedEventArgs> OnTutorialSaveRequested;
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
        _service.SaveTutorial(objects, tasks, targetAreas);
    }
    
    public void OnChange(Action<TutorialSaveRequestedEventArgs> listener)
    {
        OnTutorialSaveRequested += listener;
    }

    public void RemoveListener(Action<TutorialSaveRequestedEventArgs> listener)
    {
        OnTutorialSaveRequested -= listener;
    }
}