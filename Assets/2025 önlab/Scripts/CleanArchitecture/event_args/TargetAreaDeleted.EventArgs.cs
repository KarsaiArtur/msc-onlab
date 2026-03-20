using System;

public class TargetAreaDeletedEventArgs : EventArgs
{
    public string objectId;

    public TargetAreaDeletedEventArgs(string objectId)
    {
        this.objectId = objectId;
    }
}