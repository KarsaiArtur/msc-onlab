using System;
using System.Threading.Tasks;

public class RejectFriendInviteUsecase
{
    private readonly IFriendsService _friendsService;

    public event Action<FriendInviteRejectedEventArgs> OnFriendInviteRejected;

    public RejectFriendInviteUsecase(IFriendsService friendsService)
    {
        _friendsService = friendsService;
    }

    public async Task RejectFriendInvite(string friendInviteId)
    {
        await _friendsService.RejectFriendInvite(friendInviteId);
        OnFriendInviteRejected?.Invoke(new FriendInviteRejectedEventArgs(friendInviteId));
    }

    public void OnChange(Action<FriendInviteRejectedEventArgs> listener)
    {
        OnFriendInviteRejected += listener;
    }

    public void RemoveListener(Action<FriendInviteRejectedEventArgs> listener)
    {
        OnFriendInviteRejected -= listener;
    }
}