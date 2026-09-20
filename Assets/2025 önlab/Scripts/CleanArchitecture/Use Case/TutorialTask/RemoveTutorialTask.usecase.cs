using System;

public class RemoveTutorialTaskUsecase
{
    public event Action<TutorialTaskRemovedEventArgs> OnDeletedChanged;
    private readonly ITutorialTaskService _service;
    public RemoveTutorialTaskUsecase(ITutorialTaskService service)
    {
        _service = service;
    }

    public void RemoveTutorialTask(string id)
    {
        var newValue = _service.RemoveTutorialTask(id);
        OnDeletedChanged?.Invoke(newValue);
    }

    public void RemoveTutorialTaskByObjectId(string objectId)
    {
        var newValue = _service.RemoveTutorialTaskByObjectId(objectId);
        OnDeletedChanged?.Invoke(newValue);
    }

    public void ClearTutorialTasks()
    {
        _service.ClearTutorialTasks();
    }
    
    public void OnChange(Action<TutorialTaskRemovedEventArgs> listener)
    {
        OnDeletedChanged += listener;
    }

    public void RemoveListener(Action<TutorialTaskRemovedEventArgs> listener)
    {
        OnDeletedChanged -= listener;
    }
}