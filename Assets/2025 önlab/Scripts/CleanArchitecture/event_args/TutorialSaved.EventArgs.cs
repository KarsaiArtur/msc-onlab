using System;

public class TutorialSavedEventArgs : EventArgs
{
    public TutorialDto tutorialDto;

    public TutorialSavedEventArgs(TutorialDto tutorialDto)
    {
        this.tutorialDto = tutorialDto;
    }
}