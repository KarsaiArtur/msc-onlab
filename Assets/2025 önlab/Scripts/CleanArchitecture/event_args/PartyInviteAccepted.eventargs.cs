using System;

public class PartyInviteAcceptedEventArgs : EventArgs
{
    public string partyInviteId;

    public PartyInviteAcceptedEventArgs(string partyInviteId)
    {
        this.partyInviteId = partyInviteId;
    }
}