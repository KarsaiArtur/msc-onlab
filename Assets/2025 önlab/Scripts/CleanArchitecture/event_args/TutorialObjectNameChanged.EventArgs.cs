using System;

public class TutorialObjectNameChangedEventArgs : EventArgs
{
    public string objectId;
    public string newName;

    public TutorialObjectNameChangedEventArgs(string objectId, string newName)
    {
        this.objectId = objectId;
        this.newName = newName;
    }
}