using System;
using System.Threading.Tasks;

public class AcceptFriendInviteUsecase
{
    public event Action<EventArgs> OnFriendInviteAccepted;
    private readonly IFriendsService _service;
    public AcceptFriendInviteUsecase(IFriendsService service)
    {
        _service = service;
    }

    public async Task AcceptFriendInvite(string requestId)
    {
        await _service.AcceptFriendInvite(requestId);
        OnFriendInviteAccepted?.Invoke(new EventArgs());
    }
    
    public void OnChange(Action<EventArgs> listener)
    {
        OnFriendInviteAccepted += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnFriendInviteAccepted -= listener;
    }
}