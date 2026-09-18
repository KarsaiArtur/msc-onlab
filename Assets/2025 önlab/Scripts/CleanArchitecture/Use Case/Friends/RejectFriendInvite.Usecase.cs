using System;
using System.Threading.Tasks;

public class RejectFriendInviteUsecase
{
    public event Action<EventArgs> OnFriendInviteRejected;
    private readonly IFriendsService _service;
    public RejectFriendInviteUsecase(IFriendsService service)
    {
        _service = service;
    }

    public async Task RejectFriendInvite(string requestId)
    {
        await _service.RejectFriendInvite(requestId);
        OnFriendInviteRejected?.Invoke(new EventArgs());
    }
    
    public void OnChange(Action<EventArgs> listener)
    {
        OnFriendInviteRejected += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnFriendInviteRejected -= listener;
    }
}