using System;

public class SetTutorialTaskNameUsecase
{
    public event Action<TutorialTaskNameChangedEventArgs> OnTutorialTaskNameChanged;
    private readonly ITutorialTaskService _service;
    public SetTutorialTaskNameUsecase(ITutorialTaskService service)
    {
        _service = service;
    }

    public void SetTutorialTaskName(string taskId, string name)
    {
        var newValue = _service.SetTutorialTaskName(taskId, name);
        OnTutorialTaskNameChanged?.Invoke(newValue);
    }
    
    public void OnChange(Action<TutorialTaskNameChangedEventArgs> listener)
    {
        OnTutorialTaskNameChanged += listener;
    }

    public void RemoveListener(Action<TutorialTaskNameChangedEventArgs> listener)
    {
        OnTutorialTaskNameChanged -= listener;
    }
}