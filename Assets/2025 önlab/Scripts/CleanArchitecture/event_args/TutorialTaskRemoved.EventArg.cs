using System;

public class TutorialTaskRemovedEventArgs : EventArgs
{
    public string tutorialObjectId;
    public string taskId;
    public string firstTaskID;
    public string lastTaskID;

    public TutorialTaskRemovedEventArgs(string taskId, string tutorialObjectId, string firstTaskID, string lastTaskID)
    {
        this.tutorialObjectId = tutorialObjectId;
        this.taskId = taskId;
        this.firstTaskID = firstTaskID;
        this.lastTaskID = lastTaskID;
    }
}