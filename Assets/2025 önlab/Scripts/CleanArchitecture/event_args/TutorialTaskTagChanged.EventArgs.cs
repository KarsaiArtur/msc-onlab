using System;

public class TutorialTaskTagChangedEventArgs : EventArgs
{
    public string taskId;
    public string newTag;

    public TutorialTaskTagChangedEventArgs(string taskId, string newTag)
    {
        this.taskId = taskId;
        this.newTag = newTag;
    }
}