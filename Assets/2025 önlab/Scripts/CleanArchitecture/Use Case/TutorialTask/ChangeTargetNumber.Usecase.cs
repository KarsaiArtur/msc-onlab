using System;

public class ChangeTargetNumberUsecase
{
    public event Action<TargetNumberChangedEventArgs> OnTargetNumberChanged;
    private readonly ITutorialTaskService _service;
    public ChangeTargetNumberUsecase(ITutorialTaskService service)
    {
        _service = service;
    }

    public void ChangeTargetNumber(string taskId, bool increment)
    {
        var newValue = _service.ChangeTargetNumber(taskId, increment);
        OnTargetNumberChanged?.Invoke(newValue);
    }
    
    public void OnChange(Action<TargetNumberChangedEventArgs> listener)
    {
        OnTargetNumberChanged += listener;
    }

    public void RemoveListener(Action<TargetNumberChangedEventArgs> listener)
    {
        OnTargetNumberChanged -= listener;
    }
}