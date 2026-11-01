using System;

public class TaskIsFirstChangedEventArgs : EventArgs
{
    public string taskId;
    public bool isFirst;
    public CoopTaskPlayerType taskPlayerType;

    public TaskIsFirstChangedEventArgs(string taskId, bool isFirst, CoopTaskPlayerType taskPlayerType)
    {
        this.taskId = taskId;
        this.isFirst = isFirst;
        this.taskPlayerType = taskPlayerType;
    }
}