using System;

public class TaskCompletionChangedEventArgs : EventArgs
{
    public bool isChanged;

    public TaskCompletionChangedEventArgs(bool isChanged)
    {
        this.isChanged = isChanged;
    }
}