using System;

public class CustomObjectSharedEventArgs : EventArgs
{
    public string customObjectId;
    public string userId;

    public CustomObjectSharedEventArgs(string customObjectId, string userId)
    {
        this.customObjectId = customObjectId;
        this.userId = userId;
    }
}