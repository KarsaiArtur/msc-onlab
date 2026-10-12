using System;
using System.Collections.Generic;

public class SetActiveTargetAreasUsecase
{
    public event Action<ActiveTargetAreasChangedEventArgs> OnActiveTargetAreasChanged;
    private readonly ITargetAreaService _service;
    public SetActiveTargetAreasUsecase(ITargetAreaService service)
    {
        _service = service;
    }

    public void SetActiveTargetAreas(List<string> taskIds)
    {
        var newValue = _service.SetActiveTargetAreas(taskIds);
        OnActiveTargetAreasChanged?.Invoke(newValue);
    }
    
    public void OnChange(Action<ActiveTargetAreasChangedEventArgs> listener)
    {
        OnActiveTargetAreasChanged += listener;
    }

    public void RemoveListener(Action<ActiveTargetAreasChangedEventArgs> listener)
    {
        OnActiveTargetAreasChanged -= listener;
    }
}