using System;

public class SelectedChangedEventArgs : EventArgs
{
    public string objectId;

    public SelectedChangedEventArgs(string objectId)
    {
        this.objectId = objectId;
    }
}