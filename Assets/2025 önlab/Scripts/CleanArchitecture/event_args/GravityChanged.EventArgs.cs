using System;

public class GravityChangedEventArgs : EventArgs
{
    public bool useGravity;
    public string objectId;

    public GravityChangedEventArgs(bool useGravity, string objectId)
    {
        this.useGravity = useGravity;
        this.objectId = objectId;
    }
}