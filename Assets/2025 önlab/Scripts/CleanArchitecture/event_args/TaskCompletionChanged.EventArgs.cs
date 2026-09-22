using System;

public class TaskCompletionChangedEventArgs : EventArgs
{
    public bool isChanged;
    public bool isCompleted;

    public TaskCompletionChangedEventArgs(bool isChanged, bool isCompleted)
    {
        this.isChanged = isChanged;
        this.isCompleted = isCompleted;
    }
}