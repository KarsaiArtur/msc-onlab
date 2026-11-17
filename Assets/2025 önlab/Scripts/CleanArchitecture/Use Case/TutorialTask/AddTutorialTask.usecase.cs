using System;
using System.Collections.Generic;
using System.Linq;

public class AddTutorialTaskUsecase
{
    public event Action<TutorialTaskAddedEventArgs> OnAdded;
    private readonly ITutorialTaskService _service;
    private readonly IPlayerService _playerService;
    private readonly IPartyService _partyService;

    public AddTutorialTaskUsecase
    (
        ITutorialTaskService service,
        IPlayerService playerService,
        IPartyService partyService
    )
    {
        _service = service;
        _playerService = playerService;
        _partyService = partyService;
    }

    public void AddTutorialTask(TutorialTaskDto data)
    {
        var newValue = _service.AddTutorialTask(data);
        OnAdded?.Invoke(newValue);
    }

    public void AddTutorialTasks(List<TutorialTaskDto> data, bool isCoop)
    {
        var currentPlayerType = _partyService.GetPartyMembers().FirstOrDefault(p => p.id == _playerService.GetCurrentPlayer().id).coopTaskPlayerType;
        var currentPlayerRole = _partyService.GetPartyMembers().FirstOrDefault(p => p.id == _playerService.GetCurrentPlayer().id).role;
        _service.SetCoopSettings(isCoop, currentPlayerType, currentPlayerRole);
        var newValues = _service.AddTutorialTasks(data);
        foreach (var newValue in newValues)
        {
            OnAdded?.Invoke(newValue);
        }
    }
    
    public void OnChange(Action<TutorialTaskAddedEventArgs> listener)
    {
        OnAdded += listener;
    }

    public void RemoveListener(Action<TutorialTaskAddedEventArgs> listener)
    {
        OnAdded -= listener;
    }
}