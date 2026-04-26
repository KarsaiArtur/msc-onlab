using System;

public class SetActiveTaskUsecase
{
    public event Action<ActiveTaskChangedEventArgs> OnActiveTaskChanged;
    private readonly ITutorialTaskService _service;
    public SetActiveTaskUsecase(ITutorialTaskService service)
    {
        _service = service;
    }

    public void SetActiveTask()
    {
        var newValue = _service.SetActiveTask();
        OnActiveTaskChanged?.Invoke(newValue);
    }

    public void OnChange(Action<ActiveTaskChangedEventArgs> listener)
    {
        OnActiveTaskChanged += listener;
    }

    public void RemoveListener(Action<ActiveTaskChangedEventArgs> listener)
    {
        OnActiveTaskChanged -= listener;
    }
}