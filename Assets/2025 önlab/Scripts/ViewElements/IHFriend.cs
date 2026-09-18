using System;

[Serializable]
public class IHFriend : IHViewElement
{
    public string id;
    public string name;

    static public IHFriend CreateFromFriendDto(FriendDto dto)
    {
        return new IHFriend
        {
            id = dto.id,
            name = dto.userName,
        };
    }
}
