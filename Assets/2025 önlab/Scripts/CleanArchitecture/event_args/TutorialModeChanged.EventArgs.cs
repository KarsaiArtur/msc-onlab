using System;

public class TutorialModeChangedEventArgs : EventArgs
{
    public TutorialMode tutorialMode;

    public TutorialModeChangedEventArgs(TutorialMode tutorialMode)
    {
        this.tutorialMode = tutorialMode;
    }
}