public class IHTutorialSharedUser : IHViewElement
{
    public string userId;
    public string userName;
    public TutorialAccessLevel accessLevel;
    public bool isOwner;

    public static IHTutorialSharedUser FromDto(TutorialSharedUserDto dto, bool isOwner)
    {
        return new IHTutorialSharedUser
        {
            userId = dto.user._id,
            userName = dto.user.name,
            accessLevel = dto.accessLevel,
            isOwner = false
        };
    }
}