using System;

public class TutorialObjectTagChangedEventArgs : EventArgs
{
    public string objectId;
    public string newTag;

    public TutorialObjectTagChangedEventArgs(string objectId, string newTag)
    {
        this.objectId = objectId;
        this.newTag = newTag;
    }
}