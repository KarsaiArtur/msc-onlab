using System;

public class TutorialTaskNameChangedEventArgs : EventArgs
{
    public string taskId;
    public string newName;

    public TutorialTaskNameChangedEventArgs(string taskId, string newName)
    {
        this.taskId = taskId;
        this.newName = newName;
    }
}