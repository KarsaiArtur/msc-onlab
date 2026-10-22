using UnityEngine;

public class IHAvatarIcon : IHViewElement
{
    public AvatarIcon avatarIcon;
    public bool isSelected;

    public static IHAvatarIcon FromSprite(AvatarIcon avatarIcon, bool isSelected)
    {
        return new IHAvatarIcon
        {
            avatarIcon = avatarIcon,
            isSelected = isSelected
        };
    }
}