using System;

[Serializable]
public class FriendRelationDto : IData
{
    public string friendInviteId;
    public CachedUserData user;
    public bool isIncoming;

    string IData.id => friendInviteId;
}