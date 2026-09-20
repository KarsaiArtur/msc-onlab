using System;

public class TutorialObjectDeletedEventArgs : EventArgs
{
    public string objectId;

    public TutorialObjectDeletedEventArgs(string objectId, string taskId)
    {
        this.objectId = objectId;
    }
}