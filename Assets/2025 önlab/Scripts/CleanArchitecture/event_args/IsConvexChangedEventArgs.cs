using System;

public class IsConvexChangedEventArgs : EventArgs
{
    public bool isConvex;
    public string objectId;

    public IsConvexChangedEventArgs(bool isConvex, string objectId)
    {
        this.isConvex = isConvex;
        this.objectId = objectId;
    }
}