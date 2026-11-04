using System;

public class TutorialAccessLevelChangedEventArgs : EventArgs
{
    public string tutorialId;
    public string userId;
    public AccessLevel accessLevel;

    public TutorialAccessLevelChangedEventArgs(string tutorialId, string userId, AccessLevel accessLevel)
    {
        this.tutorialId = tutorialId;
        this.userId = userId;
        this.accessLevel = accessLevel;
    }
}