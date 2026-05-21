using System;
using System.Collections.Generic;
public class AddTutorialTaskUsecase
{
    public event Action<TutorialTaskAddedEventArgs> OnAdded;
    private readonly ITutorialTaskService _service;
    public AddTutorialTaskUsecase(ITutorialTaskService service)
    {
        _service = service;
    }

    public void AddTutorialTask(TutorialTaskDto data)
    {
        var newValue = _service.AddTutorialTask(data);
        OnAdded?.Invoke(newValue);
    }

    public void AddTutorialTasks(List<TutorialTaskDto> data)
    {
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