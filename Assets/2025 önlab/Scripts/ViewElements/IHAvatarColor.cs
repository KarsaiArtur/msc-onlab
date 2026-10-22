using UnityEngine;

public class IHAvatarColor : IHViewElement
{
    public AvatarColor avatarColor;
    public bool isSelected;

    public static IHAvatarColor FromColor(AvatarColor avatarColor, bool isSelected)
    {
        return new IHAvatarColor
        {
            avatarColor = avatarColor,
            isSelected = isSelected
        };
    }
}