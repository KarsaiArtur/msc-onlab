using System;

[Serializable]
public class GetLoggedInUserResponse
{
    public string _id;
    public string userName;
    public AvatarColorType primaryColor;
    public AvatarColorType secondaryColor;
    public AvatarIconType avatarIcon;
}