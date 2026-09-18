[System.Serializable]
public class FriendDto : IData
{
    public string userId;
    public string userName;

    public string id => userId;

    public FriendDto(string id, string name)
    {
        userId = id;
        userName = name;
    }

    public FriendDto() { }
}