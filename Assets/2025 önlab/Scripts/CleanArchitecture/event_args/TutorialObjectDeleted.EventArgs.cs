using System;

public class TutorialObjectDeletedEventArgs : EventArgs
{
    public string objectId;

    public TutorialObjectDeletedEventArgs(string objectId)
    {
        this.objectId = objectId;
    }
}