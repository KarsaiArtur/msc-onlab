using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class FriendsService : IFriendsService
{
    private readonly IHttpClientService _httpService;
    private Repository<FriendDto> _friendsRepository;
    private Repository<FriendRequestDto> _friendRequestsRepository;

    public FriendsService(Repository<FriendDto> friendsRepository, Repository<FriendRequestDto> friendRequestsRepository, IHttpClientService httpService)
    {
        _friendsRepository = friendsRepository;
        _friendRequestsRepository = friendRequestsRepository;
        _httpService = httpService;
    }

    public Task AcceptFriendInvite(string requestId) => _httpService.AcceptFriendInvite(requestId);

    public Task SendFriendInvite(string friendName) => _httpService.SendFriendInvite(friendName);

    public Task RejectFriendInvite(string requestId) => _httpService.RejectFriendInvite(requestId);

    public Task RemoveFriend(string userId) => _httpService.RemoveFriend(userId);

    public async Task<List<FriendDto>> GetFriends()
    {
        var response = await _httpService.GetFriends();

        List<FriendDto> friends = response.friends;

        _friendsRepository.ClearItems();
        _friendsRepository.AddItems(friends);

        return friends;
    }

    public async Task<List<FriendRequestDto>> GetFriendRequests()
    {
        var response = await _httpService.GetFriendRequests();

        List<FriendRequestDto> friendRequests = response.requests;

        _friendRequestsRepository.ClearItems();
        _friendRequestsRepository.AddItems(friendRequests);

        return friendRequests;
    }
}