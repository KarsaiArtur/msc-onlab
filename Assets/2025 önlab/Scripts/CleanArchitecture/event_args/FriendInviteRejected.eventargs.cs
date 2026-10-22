using System;

public class FriendInviteRejectedEventArgs : EventArgs
{
    public string friendInviteId;

    public FriendInviteRejectedEventArgs(string friendInviteId)
    {
        this.friendInviteId = friendInviteId;
    }
}