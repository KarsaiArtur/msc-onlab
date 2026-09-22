using System;
using Unity.Collections.LowLevel.Unsafe;

public class SetActiveTaskUsecase
{
    public event Action<ActiveTaskChangedEventArgs> OnActiveTaskChanged;
    private readonly ITutorialTaskService _service;
    public SetActiveTaskUsecase(ITutorialTaskService service)
    {
        _service = service;
    }

    public void ChangeActiveTask()
    {
        var newValue = _service.ChangeActiveTask();
        OnActiveTaskChanged?.Invoke(newValue);
    }

    public void SetActiveTask(string taskId)
    {
        var newValue = _service.SetActiveTask(taskId);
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