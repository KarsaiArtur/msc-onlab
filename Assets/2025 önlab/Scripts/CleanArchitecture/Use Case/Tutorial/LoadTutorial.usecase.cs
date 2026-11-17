using System;
using System.Linq;
using UnityEngine;

public class LoadTutorialUsecase
{
    public event Action<TutorialLoadedEventArgs> OnTutorialLoaded;
    private readonly ITutorialService _service;
    private readonly ITutorialTaskService _tutorialTaskService;
    private readonly ITutorialObjectService _tutorialObjectService;
    private readonly ITargetAreaService _targetAreaService;
    private readonly IPlayerService _playerService;
    private readonly IPartyService _partyService;

    public LoadTutorialUsecase
    (
        ITutorialService service,
        ITutorialTaskService tutorialTaskService,
        ITutorialObjectService tutorialObjectService,
        ITargetAreaService targetAreaService,
        IPlayerService playerService,
        IPartyService partyService
    )
    {
        _service = service;
        _tutorialTaskService = tutorialTaskService;
        _tutorialObjectService = tutorialObjectService;
        _targetAreaService = targetAreaService;
        _playerService = playerService;
        _partyService = partyService;
    }

    public void LoadTutorial(string tutorialId)
    {
        var loadTutorialDto = _service.LoadTutorial(tutorialId);
        var tutorial = _service.GetTutorial();
        var tutorialObjects = loadTutorialDto.tutorialObjects.ConvertAll(obj => TutorialObjectDto.FromData(obj));
        var targetAreas = loadTutorialDto.targetAreas.ConvertAll(area => TargetAreaDto.FromData(area));
        var tutorialTasks = loadTutorialDto.tutorialTasks.ConvertAll(task => TutorialTaskDto.FromData(task));
        var currentPlayerType = _partyService.GetPartyMembers().FirstOrDefault(p => p.id == _playerService.GetCurrentPlayer().id).coopTaskPlayerType;
        var currentPlayerRole = _partyService.GetPartyMembers().FirstOrDefault(p => p.id == _playerService.GetCurrentPlayer().id).role;

        _tutorialTaskService.SetTutorialTasks(tutorialTasks);
        _tutorialTaskService.SetCoopSettings(tutorial.isCoop, currentPlayerType, currentPlayerRole);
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