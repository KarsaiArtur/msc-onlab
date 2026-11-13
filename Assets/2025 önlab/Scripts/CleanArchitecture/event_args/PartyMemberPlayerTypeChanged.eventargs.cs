using System;

public class PartyMemberPlayerTypeChangedEventArgs : EventArgs
{
    public string playerId;
    public CoopTaskPlayerType playerType;

    public PartyMemberPlayerTypeChangedEventArgs(string playerId, CoopTaskPlayerType playerType)
    {
        this.playerId = playerId;
        this.playerType = playerType;
    }
}