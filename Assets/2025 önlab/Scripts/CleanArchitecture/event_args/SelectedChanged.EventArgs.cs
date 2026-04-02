using System;

public class SelectedChangedEventArgs : EventArgs
{
    public string objectId;
    public int index;

    public SelectedChangedEventArgs(string objectId, int index)
    {
        this.objectId = objectId;
        this.index = index;
    }
}