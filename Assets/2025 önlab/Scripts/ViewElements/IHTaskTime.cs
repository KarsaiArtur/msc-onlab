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
}
