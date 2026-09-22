using System;

public class VisibleChangedEventArgs : EventArgs
{
    public bool isVisible;
    public string objectId;

    public VisibleChangedEventArgs(bool isVisible, string objectId)
    {
        this.isVisible = isVisible;
        this.objectId = objectId;
    }
}