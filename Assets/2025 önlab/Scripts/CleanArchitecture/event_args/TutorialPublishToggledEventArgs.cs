using System;

public class TutorialPublishToggledEventArgs : EventArgs
{
    public bool IsPublished;

    public TutorialPublishToggledEventArgs(bool isPublished)
    {
        this.IsPublished = isPublished;
    }
}