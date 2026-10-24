using System;

[Serializable]
public class IHTaskTime : IHViewElement
{
    public string taskName;
    public double timeInSeconds;

    public IHTaskTime(string taskName, double timeInSeconds)
    {
        this.taskName = taskName;
        this.timeInSeconds = timeInSeconds;
    }

    public TaskTimeDto ToDto()
    {
        return new TaskTimeDto
        (
            null,
            null,
            timeInSeconds,
            taskName
        );
    }

    public static IHTaskTime FromDto(TaskTimeDto dto)
    {
        return new IHTaskTime
        (
            dto.taskName,
            dto.timeInSeconds
        );
    }
}
