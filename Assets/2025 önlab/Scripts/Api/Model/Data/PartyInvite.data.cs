using System;

public class PartyInviteData
{
    public string _id { get; set; }
    public string inviterId { get; set; }
    public string inviteeId { get; set; }
    public string partyCode { get; set; }
    public string tutorialId { get; set; }

    public PartyInviteData(string inviterId, string inviteeId, string partyCode, string tutorialId)
    {
        this.inviterId = inviterId;
        this.inviteeId = inviteeId;
        this.partyCode = partyCode;
        this.tutorialId = tutorialId;
    }
}
