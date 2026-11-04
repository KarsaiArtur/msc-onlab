public class IHCustomObjectSharedUser : IHViewElement
{
    public CachedUserData userData;
    public AccessLevel accessLevel;
    public bool isOwner;

    public static IHCustomObjectSharedUser FromDto(CustomObjectSharedUserDto dto)
    {
        return new IHCustomObjectSharedUser
        {
            userData = dto.user,
            accessLevel = dto.accessLevel,
            isOwner = false
        };
    }
}