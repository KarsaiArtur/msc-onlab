using System;
using System.Collections.Generic;

public class SetActiveTaskUsecase
{
    public event Action<ActiveTaskChangedEventArgs> OnActiveTaskChanged;
    private readonly ITutorialTaskService _service;
    public SetActiveTaskUsecase(ITutorialTaskService service)
    {
        _service = service;
    }

    public void ChangeActiveTask(string taskId)
    {
        var newValue = _service.ChangeActiveTask(taskId);
        OnActiveTaskChanged?.Invoke(newValue);
    }

    public void SetActiveTask(List<string> taskIds, string prevTaskId)
    {
        var newValue = _service.SetActiveTask(taskIds, prevTaskId);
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