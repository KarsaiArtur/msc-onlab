using UnityEngine;

public class IHShareFriend : IHViewElement
{
    public CachedUserData userData;
    public bool isAlreadyShared;

    public static IHShareFriend FromDto(CachedUserData dto, bool isAlreadyShared)
    {
        return new IHShareFriend
        {
            userData = dto,
            isAlreadyShared = isAlreadyShared
        };
    }
}