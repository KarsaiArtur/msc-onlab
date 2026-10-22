public class IHFriendRelation : IHViewElement
{
    public string friendInviteId;
    public CachedUserData user;
    public bool isIncoming;

    public static IHFriendRelation FromDto(FriendRelationDto dto)
    {
        return new IHFriendRelation
        {
            friendInviteId = dto.friendInviteId,
            user = dto.user,
            isIncoming = dto.isIncoming
        };
    }
}