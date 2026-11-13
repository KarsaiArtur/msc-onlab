using System;

[Serializable]
public class IHPartyMember : IHViewElement
{
    public CachedUserData cachedUserData;
    public PartyRole role;
    public CoopTaskPlayerType coopTaskPlayerType;

    static public IHPartyMember CreateFromPartyMemberDto(PartyMemberDto dto)
    {
        return new IHPartyMember
        {
            cachedUserData = dto.cachedUserData,
            role = dto.role,
            coopTaskPlayerType = dto.coopTaskPlayerType
        };
    }
}
