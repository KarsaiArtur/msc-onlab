using System;

public class TaskCompletionChangedEventArgs : EventArgs
{
    public bool isChanged;
    public bool isReady;
    public string taskId;

    public TaskCompletionChangedEventArgs(bool isChanged, bool isReady, string taskId)
    {
        this.isChanged = isChanged;
        this.isReady = isReady;
        this.taskId = taskId;
    }
}