using System;

public class TaskIsFirstChangedEventArgs : EventArgs
{
    public string taskId;
    public bool isFirst;

    public TaskIsFirstChangedEventArgs(string taskId, bool isFirst)
    {
        this.taskId = taskId;
        this.isFirst = isFirst;
    }
}