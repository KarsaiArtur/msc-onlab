using System.Collections.Generic;
using System.Threading.Tasks;

public interface IFriendsService
{
    Task SendFriendInvite(string playerName);
    Task AcceptFriendInvite(string requestId);
    Task RejectFriendInvite(string requestId);
    Task RemoveFriend(string userId);
    Task<List<FriendDto>> GetFriends();
    Task<List<FriendRequestDto>> GetFriendRequests();
}