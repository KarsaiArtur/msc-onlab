using System;

public class CustomObjectAccessLevelChangedEventArgs : EventArgs
{
    public string customObjectId;
    public string userId;
    public AccessLevel accessLevel;

    public CustomObjectAccessLevelChangedEventArgs(string customObjectId, string userId, AccessLevel accessLevel)
    {
        this.customObjectId = customObjectId;
        this.userId = userId;
        this.accessLevel = accessLevel;
    }
}