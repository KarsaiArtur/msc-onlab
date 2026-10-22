using System;

public class AvatarIconChangedEventArgs : EventArgs
{
    public AvatarIconType avatarIconType;

    public AvatarIconChangedEventArgs(AvatarIconType avatarIconType)
    {
        this.avatarIconType = avatarIconType;
    }
}