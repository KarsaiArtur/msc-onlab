using System;

public class TutorialSaveRequestedEventArgs : EventArgs
{
    public InteractiveObjectDto interactiveObject;

    public TutorialSaveRequestedEventArgs(InteractiveObjectDto interactiveObject)
    {
        this.interactiveObject = interactiveObject;
    }
}