using System;

public class TaskTimeSavedEventArgs : EventArgs
{
    public TaskTimeDto taskTime;
    public double timeInSeconds;

    public TaskTimeSavedEventArgs(TaskTimeDto taskTime, double timeInSeconds)
    {
        this.taskTime = taskTime;
        this.timeInSeconds = timeInSeconds;
    }
}