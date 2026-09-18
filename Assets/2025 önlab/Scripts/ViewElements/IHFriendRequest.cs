using System;

[Serializable]
public class IHFriendRequest : IHViewElement
{
    public string requestId;
    public string userName;

    static public IHFriendRequest CreateFromFriendRequestDto(FriendRequestDto dto)
    {
        return new IHFriendRequest
        {
            requestId = dto.id,
            userName = dto.user.userName,
        };
    }
}
