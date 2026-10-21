using System;

[Serializable]
public class IHTaskTime : IHViewElement
{
    public string name;
    public double timeInSeconds;

    public IHTaskTime(string name, double timeInSeconds)
    {
        this.name = name;
        this.timeInSeconds = timeInSeconds;
    }
}
