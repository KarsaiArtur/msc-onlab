using UnityEngine;

public class IHShareFriend : IHViewElement
{
    public string userId;
    public string userName;
    public bool isAlreadyShared;

    public static IHShareFriend FromDto(CachedUserData dto, bool isAlreadyShared)
    {
        return new IHShareFriend
        {
            userId = dto._id,
            userName = dto.name,
            isAlreadyShared = isAlreadyShared
        };
    }
}