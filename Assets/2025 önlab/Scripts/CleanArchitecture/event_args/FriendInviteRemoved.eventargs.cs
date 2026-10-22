using System;

public class FriendInviteRemovedEventArgs : EventArgs
{
    public string friendInviteId;

    public FriendInviteRemovedEventArgs(string friendInviteId)
    {
        this.friendInviteId = friendInviteId;
    }
}