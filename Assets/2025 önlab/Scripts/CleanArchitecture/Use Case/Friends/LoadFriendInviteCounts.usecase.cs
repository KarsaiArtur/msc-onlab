using System;
using System.Threading.Tasks;

public class LoadFriendInviteCountsUsecase
{
    private readonly IFriendsService _friendsService;

    public event Action<EventArgs> OnCountsChanged;

    public LoadFriendInviteCountsUsecase(IFriendsService friendsService)
    {
        _friendsService = friendsService;
    }

    public async Task Load()
    {
        await _friendsService.LoadCounts();
        OnCountsChanged?.Invoke(EventArgs.Empty);
    }

    public int GetCount(FriendTabCountType countType)
    {
        switch (countType)
        {
            case FriendTabCountType.FRIENDS:
                return _friendsService.GetFriendsCount();

            case FriendTabCountType.PENDING:
                return _friendsService.GetPendingCount();

            case FriendTabCountType.INCOMING:
                return _friendsService.GetIncomingCount();

            default:
                return 0;
        }
    }

    public void OnChange(Action<EventArgs> listener)
    {
        OnCountsChanged += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnCountsChanged -= listener;
    }
}