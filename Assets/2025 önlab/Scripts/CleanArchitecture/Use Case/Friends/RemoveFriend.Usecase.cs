using System;
using System.Threading.Tasks;

public class RemoveFriendInviteUsecase
{
    private readonly IFriendsService _friendsService;

    public event Action<FriendInviteRemovedEventArgs> OnFriendInviteRemoved;

    public RemoveFriendInviteUsecase(IFriendsService friendsService)
    {
        _friendsService = friendsService;
    }

    public async Task RemoveFriendInvite(string friendInviteId)
    {
        await _friendsService.RemoveFriendInvite(friendInviteId);
        OnFriendInviteRemoved?.Invoke(new FriendInviteRemovedEventArgs(friendInviteId));
    }

    public void OnChange(Action<FriendInviteRemovedEventArgs> listener)
    {
        OnFriendInviteRemoved += listener;
    }

    public void RemoveListener(Action<FriendInviteRemovedEventArgs> listener)
    {
        OnFriendInviteRemoved -= listener;
    }
}