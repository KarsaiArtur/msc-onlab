using System;

public class TutorialTaskDescriptionChangedEventArgs : EventArgs
{
    public string taskId;
    public string newDescription;

    public TutorialTaskDescriptionChangedEventArgs(string taskId, string newDescription)
    {
        this.taskId = taskId;
        this.newDescription = newDescription;
    }
}