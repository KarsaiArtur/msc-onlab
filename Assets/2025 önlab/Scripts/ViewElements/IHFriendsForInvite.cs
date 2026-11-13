using System;

[Serializable]
public class IHFriendForInvite : IHViewElement
{
    public CachedUserData userData;
    public bool inviteSent;

    public static IHFriendForInvite CreateFromDto(FriendForInviteDto dto)
    {
        return new IHFriendForInvite
        {
            userData = dto.user,
            inviteSent = dto.inviteSent
        };
    }
}