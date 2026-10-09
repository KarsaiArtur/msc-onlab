using System;

public class TutorialSetEventArgs : EventArgs
{
    public TutorialDto tutorialDto;

    public TutorialSetEventArgs(TutorialDto tutorialDto)
    {
        this.tutorialDto = tutorialDto;
    }
}