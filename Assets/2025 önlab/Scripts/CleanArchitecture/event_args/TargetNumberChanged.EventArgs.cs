using System;

public class TargetNumberChangedEventArgs : EventArgs
{
    public string taskId;
    public int targetNumber;

    public TargetNumberChangedEventArgs( int targetNumber, string taskId)
    {
        this.taskId = taskId;
        this.targetNumber = targetNumber;
    }
}