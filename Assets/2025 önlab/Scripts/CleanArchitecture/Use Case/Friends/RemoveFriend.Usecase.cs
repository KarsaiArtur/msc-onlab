using System;
using System.Threading.Tasks;

public class RemoveFriendUsecase
{
    public event Action<EventArgs> OnFriendRemoved;
    private readonly IFriendsService _service;
    public RemoveFriendUsecase(IFriendsService service)
    {
        _service = service;
    }

    public async Task RemoveFriend(string playerId)
    {
        await _service.RemoveFriend(playerId);
        OnFriendRemoved?.Invoke(new EventArgs());
    }
    
    public void OnChange(Action<EventArgs> listener)
    {
        OnFriendRemoved += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnFriendRemoved -= listener;
    }
}