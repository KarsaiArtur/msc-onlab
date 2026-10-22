using System;

public class FriendInviteCancelledEventArgs : EventArgs
{
    public string friendInviteId;

    public FriendInviteCancelledEventArgs(string friendInviteId)
    {
        this.friendInviteId = friendInviteId;
    }
}