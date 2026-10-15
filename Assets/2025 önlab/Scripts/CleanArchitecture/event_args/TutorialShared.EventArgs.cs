using System;

public class TutorialSharedEventArgs : EventArgs
{
    public string tutorialId;
    public string userId;

    public TutorialSharedEventArgs(string tutorialId, string userId)
    {
        this.tutorialId = tutorialId;
        this.userId = userId;
    }
}