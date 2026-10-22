using System.Collections.Generic;

public class IHTutorialTimeCompareItem : IHViewElement
{
    public List<string> playerNames;
    public double timeInSeconds;
    public List<IHTaskTime> taskTimes;

    public IHTutorialTimeCompareItem() { }

    public IHTutorialTimeCompareItem(List<string> playerNames, double timeInSeconds, List<IHTaskTime> taskTimes)
    {
        this.playerNames = playerNames;
        this.timeInSeconds = timeInSeconds;
        this.taskTimes = taskTimes;
    }
}