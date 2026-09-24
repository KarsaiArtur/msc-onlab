using System;

public class ToggleDetectModeUsecase
{
    public event Action<DetectModeChangedEventArgs> OnDetectModeChanged;
    private readonly ITutorialTaskService _service;
    public ToggleDetectModeUsecase(ITutorialTaskService service)
    {
        _service = service;
    }

    public void ToggleDetectMode(string taskId)
    {
        var newValue = _service.ToggleDetectMode(taskId);
        OnDetectModeChanged?.Invoke(newValue);
    }
    
    public void SetDetectMode(string taskId, DetectMode detectMode)
    {
        var newValue = _service.SetDetectMode(taskId, detectMode);
        OnDetectModeChanged?.Invoke(newValue);
    }
    
    public void OnChange(Action<DetectModeChangedEventArgs> listener)
    {
        OnDetectModeChanged += listener;
    }

    public void RemoveListener(Action<DetectModeChangedEventArgs> listener)
    {
        OnDetectModeChanged -= listener;
    }
}