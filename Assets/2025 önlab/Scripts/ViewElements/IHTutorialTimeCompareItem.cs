using System.Collections.Generic;
using System.Linq;

public class IHTutorialTimeCompareItem : IHViewElement
{
    public string tutorialTimeId;
    public double timeInSeconds;
    public List<IHTaskTime> taskTimes;
    public List<CachedUserData> players;

    public IHTutorialTimeCompareItem() { }

    public IHTutorialTimeCompareItem(string tutorialTimeId, double timeInSeconds, List<IHTaskTime> taskTimes, List<CachedUserData> players = null)
    {
        this.tutorialTimeId = tutorialTimeId;
        this.players = players;
        this.timeInSeconds = timeInSeconds;
        this.taskTimes = taskTimes;
    }

    public TutorialTimeCompareItemDto ToDto()
    {
        return new TutorialTimeCompareItemDto
        (
            tutorialTimeId,
            timeInSeconds,
            taskTimes.Select(t => t.ToDto()).ToList(),
            players
        );
    }

    public static IHTutorialTimeCompareItem FromDto(TutorialTimeCompareItemDto dto)
    {
        return new IHTutorialTimeCompareItem
        (
            dto.tutorialTimeId,
            dto.timeInSeconds,
            dto.taskTimes.Select(t => IHTaskTime.FromDto(t)).ToList(),
            dto.players
        );
    }
}