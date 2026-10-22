[System.Serializable]
public class PlayerDto : IData
{
    public string _id;
    public string name;
    public AvatarColorType primaryColor;
    public AvatarColorType secondaryColor;
    public AvatarIconType avatarIcon;

    public string id => _id;

    public PlayerDto(string id, string name, AvatarColorType primaryColor = AvatarColorType.BLACK, AvatarColorType secondaryColor = AvatarColorType.DARK_GRAY, AvatarIconType avatarIcon = AvatarIconType.USER)
    {
        _id = id;
        this.name = name;
        this.primaryColor = primaryColor;
        this.secondaryColor = secondaryColor;
        this.avatarIcon = avatarIcon;
    }

    public PlayerDto() { }

    public static PlayerDto FromData(CachedUserData data)
    {
        if (data == null)
        {
            return null;
        }
        
        return new PlayerDto(data._id, data.name, data.primaryColor, data.secondaryColor, data.avatarIcon);
    }

    public CachedUserData ToData()
    {
        return new CachedUserData(_id, name, primaryColor, secondaryColor, avatarIcon);
    }
}