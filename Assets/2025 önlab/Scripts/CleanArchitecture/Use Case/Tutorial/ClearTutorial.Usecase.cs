/*using System;
using UnityEngine;

public class ClearTutorialUsecase
{
    public event Action<EventArgs> OnTutorialCleared;
    private readonly ITutorialService _service;
    private readonly ITutorialTaskService _tutorialTaskService;
    private readonly ITutorialObjectService _tutorialObjectService;
    private readonly ITargetAreaService _targetAreaService;
    public LoadTutorialUsecase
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

    public void LoadTutorial(string tutorialId)
    {
        var loadTutorialDto = _service.LoadTutorial(tutorialId);
        var tutorial = TutorialDto.FromData(loadTutorialDto.tutorial);
        var tutorialObjects = loadTutorialDto.tutorialObjects.ConvertAll(obj => TutorialObjectDto.FromData(obj));
        var targetAreas = loadTutorialDto.targetAreas.ConvertAll(area => TargetAreaDto.FromData(area));
        var tutorialTasks = loadTutorialDto.tutorialTasks.ConvertAll(task => TutorialTaskDto.FromData(task));

        _tutorialTaskService.ClearTutorialTasks(tutorialTasks);
        _tutorialObjectService.ClearTutorialObjects(tutorialObjects);
        _targetAreaService.SetTargetAreas(targetAreas);
        OnTutorialCleared?.Invoke(new EventArgs());
    }
    
    public void OnChange(Action<EventArgs> listener)
    {
        OnTutorialCleared += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnTutorialCleared -= listener;
    }
}*/