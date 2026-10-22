using System;

public class FriendInviteAcceptedEventArgs : EventArgs
{
    public string friendInviteId;

    public FriendInviteAcceptedEventArgs(string friendInviteId)
    {
        this.friendInviteId = friendInviteId;
    }
}