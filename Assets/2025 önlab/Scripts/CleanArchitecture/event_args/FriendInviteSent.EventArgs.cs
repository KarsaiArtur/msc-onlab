using System;

public class FriendInviteSentEventArgs : EventArgs
{
    public string userId;

    public FriendInviteSentEventArgs(string userId)
    {
        this.userId = userId;
    }
}