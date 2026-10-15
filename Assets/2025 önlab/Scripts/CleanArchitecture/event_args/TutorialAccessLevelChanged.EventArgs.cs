using System;

public class TutorialAccessLevelChangedEventArgs : EventArgs
{
    public string tutorialId;
    public string userId;
    public TutorialAccessLevel accessLevel;

    public TutorialAccessLevelChangedEventArgs(string tutorialId, string userId, TutorialAccessLevel accessLevel)
    {
        this.tutorialId = tutorialId;
        this.userId = userId;
        this.accessLevel = accessLevel;
    }
}