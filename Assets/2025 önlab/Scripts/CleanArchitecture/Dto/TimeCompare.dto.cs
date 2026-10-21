using System.Collections.Generic;

public class TimeCompareDto
{
    public string tutorialId;
    public double timeInSeconds;
    public List<TaskTimeDto> taskTimes;

    public TimeCompareDto() { }

    public TimeCompareDto(string tutorialId, double timeInSeconds, List<TaskTimeDto> taskTimes)
    {
        this.tutorialId = tutorialId;
        this.timeInSeconds = timeInSeconds;
        this.taskTimes = taskTimes;
    }
}