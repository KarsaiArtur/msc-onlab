using System;
using System.Threading.Tasks;

public class SendFriendInviteUsecase
{
    private readonly IFriendsService _friendsService;

    public event Action<FriendInviteSentEventArgs> OnFriendInviteSent;

    public SendFriendInviteUsecase(IFriendsService friendsService)
    {
        _friendsService = friendsService;
    }

    public async Task SendFriendInvite(string userId)
    {
        await _friendsService.SendFriendInvite(userId);
        OnFriendInviteSent?.Invoke(new FriendInviteSentEventArgs(userId));
    }

    public void OnChange(Action<FriendInviteSentEventArgs> listener)
    {
        OnFriendInviteSent += listener;
    }

    public void RemoveListener(Action<FriendInviteSentEventArgs> listener)
    {
        OnFriendInviteSent -= listener;
    }
}