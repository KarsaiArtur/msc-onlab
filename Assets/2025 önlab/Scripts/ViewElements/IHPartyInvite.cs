using System;

[Serializable]
public class IHPartyInvite : IHViewElement
{
    public string partyInviteId;
    public CachedUserData userData;
    public string partyCode;
    public string tutorialTitle;

    public static IHPartyInvite CreateFromDto(PartyInviteDto dto)
    {
        return new IHPartyInvite
        {
            partyInviteId = dto.partyInviteId,
            userData = dto.user,
            partyCode = dto.partyCode,
            tutorialTitle = dto.tutorialTitle
        };
    }
}