using System;
using UnityEngine;

public class LoadTutorialUsecase
{
    public event Action<TutorialLoadedEventArgs> OnTutorialLoaded;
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

        _tutorialTaskService.SetTutorialTasks(tutorialTasks);
        _tutorialObjectService.SetTutorialObjects(tutorialObjects);
        _targetAreaService.SetTargetAreas(targetAreas);
        OnTutorialLoaded?.Invoke(new TutorialLoadedEventArgs(tutorial, tutorialObjects, targetAreas, tutorialTasks));
    }
    
    public void OnChange(Action<TutorialLoadedEventArgs> listener)
    {
        OnTutorialLoaded += listener;
    }

    public void RemoveListener(Action<TutorialLoadedEventArgs> listener)
    {
        OnTutorialLoaded -= listener;
    }
}