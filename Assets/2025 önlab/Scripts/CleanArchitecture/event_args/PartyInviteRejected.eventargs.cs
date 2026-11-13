using System;

public class PartyInviteRejectedEventArgs : EventArgs
{
    public string partyInviteId;

    public PartyInviteRejectedEventArgs(string partyInviteId)
    {
        this.partyInviteId = partyInviteId;
    }
}