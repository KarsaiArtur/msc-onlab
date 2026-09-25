using System;

public class SetActiveTargetAreasUsecase
{
    public event Action<ActiveTargetAreasChangedEventArgs> OnActiveTargetAreasChanged;
    private readonly ITargetAreaService _service;
    public SetActiveTargetAreasUsecase(ITargetAreaService service)
    {
        _service = service;
    }

    public void SetActiveTargetAreas(string taskId, DetectMode detectMode)
    {
        var newValue = _service.SetActiveTargetAreas(taskId, detectMode);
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