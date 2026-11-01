[System.Serializable]
public class PartyMemberDto : IData
{
    public string _id;
    public string name;
    public PartyRole role;
    public CoopTaskPlayerType coopTaskPlayerType = CoopTaskPlayerType.PLAYER_ONE;

    public string id => _id;

    public PartyMemberDto(
        string id,
        string name,
        PartyRole role
    )
    {
        _id = id;
        this.name = name;
        this.role = role;
    }

    public PartyMemberDto() { }

    static public PartyMemberDto CreateFromPlayerDto(PlayerDto playerData, PartyRole role)
    {
        return new PartyMemberDto(playerData.id, playerData.name, role);
    }
}