using System;
using System.Threading.Tasks;

public class CancelFriendInviteUsecase
{
    private readonly IFriendsService _friendsService;

    public event Action<FriendInviteCancelledEventArgs> OnFriendInviteCancelled;

    public CancelFriendInviteUsecase(IFriendsService friendsService)
    {
        _friendsService = friendsService;
    }

    public async Task CancelFriendInvite(string friendInviteId)
    {
        await _friendsService.CancelFriendInvite(friendInviteId);
        OnFriendInviteCancelled?.Invoke(new FriendInviteCancelledEventArgs(friendInviteId));
    }

    public void OnChange(Action<FriendInviteCancelledEventArgs> listener)
    {
        OnFriendInviteCancelled += listener;
    }

    public void RemoveListener(Action<FriendInviteCancelledEventArgs> listener)
    {
        OnFriendInviteCancelled -= listener;
    }
}