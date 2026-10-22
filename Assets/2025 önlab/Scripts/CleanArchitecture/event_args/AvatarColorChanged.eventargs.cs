using System;

public class AvatarColorChangedEventArgs : EventArgs
{
    public AvatarColorType avatarColorType;

    public AvatarColorChangedEventArgs(AvatarColorType avatarColorType)
    {
        this.avatarColorType = avatarColorType;
    }
}