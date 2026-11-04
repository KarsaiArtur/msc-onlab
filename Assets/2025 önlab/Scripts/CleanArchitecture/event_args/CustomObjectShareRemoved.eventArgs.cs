using System;

public class CustomObjectShareRemovedEventArgs : EventArgs
{
    public string customObjectId;
    public string userId;

    public CustomObjectShareRemovedEventArgs(string customObjectId, string userId)
    {
        this.customObjectId = customObjectId;
        this.userId = userId;
    }
}