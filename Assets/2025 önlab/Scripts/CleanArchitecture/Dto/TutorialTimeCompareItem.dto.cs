using System.Collections.Generic;

public class TutorialTimeCompareItemDto
{
    public string tutorialTimeId;
    public double timeInSeconds;
    public List<TaskTimeDto> taskTimes;
    public List<CachedUserData> players;

    public TutorialTimeCompareItemDto() { }

    public TutorialTimeCompareItemDto(string tutorialTimeId, double timeInSeconds, List<TaskTimeDto> taskTimes, List<CachedUserData> players)
    {
        this.tutorialTimeId = tutorialTimeId;
        this.timeInSeconds = timeInSeconds;
        this.taskTimes = taskTimes;
        this.players = players;
    }
}