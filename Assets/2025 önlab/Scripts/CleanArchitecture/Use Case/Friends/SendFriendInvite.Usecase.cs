using System;
using System.Threading.Tasks;

public class SendFriendInviteUsecase
{
    public event Action<FriendInviteSentEventArgs> OnFriendInviteSent;
    private readonly IFriendsService _service;
    public SendFriendInviteUsecase(IFriendsService service)
    {
        _service = service;
    }

    public async Task SendFriendInvite(string friendName)
    {
        await _service.SendFriendInvite(friendName);
        OnFriendInviteSent?.Invoke(new FriendInviteSentEventArgs(true, string.Empty));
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