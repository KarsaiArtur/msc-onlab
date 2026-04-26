using System;

public class LockedChangedEventArgs : EventArgs
{
    public bool isLocked;
    public string objectId;

    public LockedChangedEventArgs(bool isLocked, string objectId)
    {
        this.isLocked = isLocked;
        this.objectId = objectId;
    }
}