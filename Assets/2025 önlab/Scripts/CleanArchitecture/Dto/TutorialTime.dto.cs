using System.Collections.Generic;

public class TutorialTimeDto : IData
{
    public string id;
    string IData.id => id;
    public string tutorialId;
    public List<string> playerIds = new List<string>();
    public double timeInSeconds;
    public List<TaskTimeDto> taskTimes = new List<TaskTimeDto>();
    public double startTime;

    public TutorialTimeDto() { }

    public TutorialTimeDto(string id, string tutorialId, List<string> playerIds, double timeInSeconds, List<TaskTimeDto> taskTimes, double startTime)
    {
        this.id = id;
        this.tutorialId = tutorialId;
        this.playerIds = playerIds;
        this.timeInSeconds = timeInSeconds;
        this.taskTimes = taskTimes;
        this.startTime = startTime;
    }

    public TutorialTimeData ToData()
    {
        return new TutorialTimeData
        (
            id,
            tutorialId,
            playerIds,
            timeInSeconds
        );
    }

    public static TutorialTimeDto FromData(TutorialTimeData data)
    {
        return new TutorialTimeDto
        (
            data._id,
            data.tutorialId,
            data.playerIds,
            data.timeInSeconds,
            new List<TaskTimeDto>(),
            0
        );
    }
}