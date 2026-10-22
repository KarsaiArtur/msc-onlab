using System;

[Serializable]
public class CachedUserData
{
    public string _id;
    public string name;
    public AvatarColorType primaryColor;
    public AvatarColorType secondaryColor;
    public AvatarIconType avatarIcon;

    public CachedUserData(string id, string name, AvatarColorType primaryColor = AvatarColorType.WHITE, AvatarColorType secondaryColor = AvatarColorType.BLACK, AvatarIconType avatarIcon = AvatarIconType.USER)
    {
        this._id = id;
        this.name = name;
        this.primaryColor = primaryColor;
        this.secondaryColor = secondaryColor;
        this.avatarIcon = avatarIcon;
    }

    public CachedUserData()
    {
    }
}