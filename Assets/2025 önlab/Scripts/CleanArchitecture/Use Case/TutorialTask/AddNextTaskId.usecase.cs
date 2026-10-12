using System;
using System.Collections.Generic;

public class AddNextTaskIdUsecase
{
    public event Action<NextTaskIdsChangedEventArgs> OnNextTaskIdsChanged;
    private readonly ITutorialTaskService _service;
    public AddNextTaskIdUsecase(ITutorialTaskService service)
    {
        _service = service;
    }

    public void AddNextTaskId(string taskId, string nextTaskId)
    {
        var newValue = _service.AddNextTaskId(taskId, nextTaskId);
        OnNextTaskIdsChanged?.Invoke(newValue);
    }

    public void RemoveNextTaskId(string taskId, string nextTaskId)
    {
        var newValue = _service.RemoveNextTaskId(taskId, nextTaskId);
        OnNextTaskIdsChanged?.Invoke(newValue);
    }

    public void SetNextTaskIds(string taskId, HashSet<string> nextTaskIds)
    {
        var newValue = _service.SetNextTaskIds(taskId, nextTaskIds);
        OnNextTaskIdsChanged?.Invoke(newValue);
    }

    public void OnChange(Action<NextTaskIdsChangedEventArgs> listener)
    {
        OnNextTaskIdsChanged += listener;
    }

    public void RemoveListener(Action<NextTaskIdsChangedEventArgs> listener)
    {
        OnNextTaskIdsChanged -= listener;
    }
}