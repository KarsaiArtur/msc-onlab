public class IHTutorialSharedUser : IHViewElement
{
    public CachedUserData userData;
    public TutorialAccessLevel accessLevel;
    public bool isOwner;

    public static IHTutorialSharedUser FromDto(TutorialSharedUserDto dto)
    {
        return new IHTutorialSharedUser
        {
            userData = dto.user,
            accessLevel = dto.accessLevel,
            isOwner = false
        };
    }
}