using System;

public class PartyMemberRoleChangedEventArgs : EventArgs
{
    public string playerId;
    public PartyRole role;

    public PartyMemberRoleChangedEventArgs(string playerId, PartyRole role)
    {
        this.playerId = playerId;
        this.role = role;
    }
}