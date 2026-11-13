[System.Serializable]
public class PartyMemberDto : IData
{
    public CachedUserData cachedUserData;
    public PartyRole role;
    public CoopTaskPlayerType coopTaskPlayerType = CoopTaskPlayerType.PLAYER_ONE;

    public string id => cachedUserData._id;

    public PartyMemberDto(
        CachedUserData cachedUserData,
        PartyRole role
    )
    {
        this.cachedUserData = cachedUserData;
        this.role = role;
    }

    public PartyMemberDto() { }

    static public PartyMemberDto CreateFromPlayerDto(PlayerDto playerData, PartyRole role)
    {
        return new PartyMemberDto(playerData.ToData(), role);
    }
}