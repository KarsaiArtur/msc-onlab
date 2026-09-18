[System.Serializable]
public class FriendRequestDto : IData
{
    public string friendInviteId;
    public FriendDto user;

    public string id => friendInviteId;

    public FriendRequestDto(string id, FriendDto user)
    {
        friendInviteId = id;
        this.user = user;
    }

    public FriendRequestDto() { }
}