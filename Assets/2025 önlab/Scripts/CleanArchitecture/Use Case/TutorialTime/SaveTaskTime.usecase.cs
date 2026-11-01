using System;

public class SaveTaskTimeUsecase
{
    public event Action<TaskTimeSavedEventArgs> OnTaskTimeSaved;
    private readonly ITutorialTimeService _service;
    public SaveTaskTimeUsecase
    (
        ITutorialTimeService service
    )
    {
        _service = service;
    }

    public void SaveTaskTime(string taskId, CoopTaskPlayerType taskType)
    {
        var tutorialTime = _service.SaveTaskTime(taskId, taskType);
        OnTaskTimeSaved?.Invoke(tutorialTime);
    }

    public void AddTaskTime(TaskTimeDto taskTimeDto, double timeInSeconds)
    {
        _service.AddTaskTime(taskTimeDto, timeInSeconds);
    }

    public void OnChange(Action<TaskTimeSavedEventArgs> listener)
    {
        OnTaskTimeSaved += listener;
    }

    public void RemoveListener(Action<TaskTimeSavedEventArgs> listener)
    {
        OnTaskTimeSaved -= listener;
    }
}