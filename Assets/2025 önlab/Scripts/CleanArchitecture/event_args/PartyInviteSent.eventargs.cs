using System;

public class PartyInviteSentEventArgs : EventArgs
{
    public string inviteeId;

    public PartyInviteSentEventArgs(string inviteeId)
    {
        this.inviteeId = inviteeId;
    }
}