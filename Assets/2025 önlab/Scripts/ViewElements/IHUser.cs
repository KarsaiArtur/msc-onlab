public class IHUser : IHViewElement
{
    public CachedUserData userData;
    public bool hasExistingRelation;

    public static IHUser FromDto(FriendSearchUserDto dto)
    {
        return new IHUser
        {
            userData = dto.user,
            hasExistingRelation = dto.hasExistingRelation
        };
    }
}