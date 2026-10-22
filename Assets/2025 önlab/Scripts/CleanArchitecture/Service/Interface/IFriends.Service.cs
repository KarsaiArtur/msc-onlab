using System.Collections.Generic;
using System.Threading.Tasks;

public interface IFriendsService
{
    void SetSearchText(string searchText);
    void ClearSearchText();
    Task<List<FriendRelationDto>> GetFriends();
    Task<List<FriendRelationDto>> GetPendingSentInvites();
    Task<List<FriendRelationDto>> GetPendingReceivedInvites();
    Task<List<FriendSearchUserDto>> SearchUsers();
    Task SendFriendInvite(string userId);
    Task AcceptFriendInvite(string friendInviteId);
    Task RejectFriendInvite(string friendInviteId);
    Task RemoveFriendInvite(string friendInviteId);
    Task CancelFriendInvite(string friendInviteId);
    int GetFriendsCount();
    int GetPendingCount();
    int GetIncomingCount();
    Task<FriendInviteCountsDto> LoadCounts();
}