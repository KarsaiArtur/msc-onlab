using System;
using System.Threading.Tasks;

public class AcceptFriendInviteUsecase
{
    private readonly IFriendsService _friendsService;

    public event Action<FriendInviteAcceptedEventArgs> OnFriendInviteAccepted;

    public AcceptFriendInviteUsecase(IFriendsService friendsService)
    {
        _friendsService = friendsService;
    }

    public async Task AcceptFriendInvite(string friendInviteId)
    {
        await _friendsService.AcceptFriendInvite(friendInviteId);
        OnFriendInviteAccepted?.Invoke(new FriendInviteAcceptedEventArgs(friendInviteId));
    }

    public void OnChange(Action<FriendInviteAcceptedEventArgs> listener)
    {
        OnFriendInviteAccepted += listener;
    }

    public void RemoveListener(Action<FriendInviteAcceptedEventArgs> listener)
    {
        OnFriendInviteAccepted -= listener;
    }
}