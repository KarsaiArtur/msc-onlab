using System;

public class MoveTutorialTaskUsecase
{
    public event Action<TutorialTaskMovedEventArgs> OnTutorialTaskMoved;
    private readonly ITutorialTaskService _service;
    public MoveTutorialTaskUsecase(ITutorialTaskService service)
    {
        _service = service;
    }

    public void MoveTutorialTask(string id, bool isUp)
    {
        var newValue = _service.MoveTutorialTask(id, isUp);
        OnTutorialTaskMoved?.Invoke(newValue);
    }

    public void OnChange(Action<TutorialTaskMovedEventArgs> listener)
    {
        OnTutorialTaskMoved += listener;
    }

    public void RemoveListener(Action<TutorialTaskMovedEventArgs> listener)
    {
        OnTutorialTaskMoved -= listener;
    }
}