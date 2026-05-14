using System;

[Serializable]
public class IHPartyMember : IHViewElement
{
    public string id;
    public string name;
    public PartyRole role;

    static public IHPartyMember CreateFromPartyMemberDto(PartyMemberDto dto)
    {
        return new IHPartyMember
        {
            id = dto.id,
            name = dto.name,
            role = dto.role
        };
    }
}
