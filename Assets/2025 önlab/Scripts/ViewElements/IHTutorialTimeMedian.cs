using System.Collections.Generic;

public class IHTutorialTimeMedian : IHViewElement
{
    public double timeInSeconds;
    public List<IHTaskTime> taskTimes;

    public IHTutorialTimeMedian() { }

    public IHTutorialTimeMedian(double timeInSeconds, List<IHTaskTime> taskTimes)
    {
        this.timeInSeconds = timeInSeconds;
        this.taskTimes = taskTimes;
    }
}
