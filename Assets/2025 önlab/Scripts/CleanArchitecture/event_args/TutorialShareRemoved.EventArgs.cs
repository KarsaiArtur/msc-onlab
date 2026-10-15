using System;

public class TutorialShareRemovedEventArgs : EventArgs
{
    public string tutorialId;
    public string userId;

    public TutorialShareRemovedEventArgs(string tutorialId, string userId)
    {
        this.tutorialId = tutorialId;
        this.userId = userId;
    }
}