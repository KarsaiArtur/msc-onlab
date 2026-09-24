using System;
using System.Collections.Generic;

public class TutorialSaveRequestedEventArgs : EventArgs
{
    public InteractiveObjectDto interactiveObject;

    public TutorialSaveRequestedEventArgs(InteractiveObjectDto interactiveObject)
    {
        this.interactiveObject = interactiveObject;
    }
}