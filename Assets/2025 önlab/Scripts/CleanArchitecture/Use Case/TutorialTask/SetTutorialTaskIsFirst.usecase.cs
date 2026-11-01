using System;

public class SetTutorialTaskIsFirstUsecase
{
    public event Action<TaskIsFirstChangedEventArgs> OnTaskIsFirstChanged;
    private readonly ITutorialTaskService _service;
    public SetTutorialTaskIsFirstUsecase(ITutorialTaskService service)
    {
        _service = service;
    }

    public void SetTutorialTaskIsFirst(string taskId, bool isFirst, CoopTaskPlayerType taskPlayerType)
    {
        var newValue = _service.SetTutorialTaskIsFirst(taskId, isFirst, taskPlayerType);
        OnTaskIsFirstChanged?.Invoke(newValue);
    }

    public void OnChange(Action<TaskIsFirstChangedEventArgs> listener)
    {
        OnTaskIsFirstChanged += listener;
    }

    public void RemoveListener(Action<TaskIsFirstChangedEventArgs> listener)
    {
        OnTaskIsFirstChanged -= listener;
    }
}