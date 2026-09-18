using System;

public class FriendInviteSentEventArgs : EventArgs
{
    public string errorMessage;
    public bool success;
    public FriendInviteSentEventArgs(bool success, string errorMessage)
    {
        this.success = success;
        this.errorMessage = errorMessage;
    }
}