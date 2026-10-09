using System;

public class TutorialUploadedEventArgs : EventArgs
{
    public TutorialDto tutorialDto;

    public TutorialUploadedEventArgs(TutorialDto tutorialDto)
    {
        this.tutorialDto = tutorialDto;
    }
}