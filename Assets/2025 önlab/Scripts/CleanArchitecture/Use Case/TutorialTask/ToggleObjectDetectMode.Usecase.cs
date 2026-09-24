using System;

public class ToggleObjectDetectModeUsecase
{
    public event Action<ObjectDetectModeChangedEventArgs> OnObjectDetectModeChanged;
    private readonly ITutorialTaskService _service;
    public ToggleObjectDetectModeUsecase(ITutorialTaskService service)
    {
        _service = service;
    }

    public void ToggleObjectDetectMode(string taskId)
    {
        var newValue = _service.ToggleObjectDetectMode(taskId);
        OnObjectDetectModeChanged?.Invoke(newValue);
    }

    public void SetObjectDetectMode(string taskId, ObjectDetectMode objectDetectMode)
    {
        var newValue = _service.SetObjectDetectMode(taskId, objectDetectMode);
        OnObjectDetectModeChanged?.Invoke(newValue);
    }
    
    public void OnChange(Action<ObjectDetectModeChangedEventArgs> listener)
    {
        OnObjectDetectModeChanged += listener;
    }

    public void RemoveListener(Action<ObjectDetectModeChangedEventArgs> listener)
    {
        OnObjectDetectModeChanged -= listener;
    }
}