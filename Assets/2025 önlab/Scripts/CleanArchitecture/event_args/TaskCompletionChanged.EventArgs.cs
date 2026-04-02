using System;

public class TaskCompletionChangedEventArgs : EventArgs
{
    public bool isCompleted;

    public TaskCompletionChangedEventArgs(bool isCompleted)
    {
        this.isCompleted = isCompleted;
    }
}