using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class FriendsService : IFriendsService
{
    private readonly IHttpClientService _httpService;
    private string _searchText = "";
    private FriendInviteCountsDto _counts = new FriendInviteCountsDto();

    public FriendsService(IHttpClientService httpService)
    {
        _httpService = httpService;
    }

    public void SetSearchText(string searchText)
    {
        _searchText = searchText ?? "";
    }

    public void ClearSearchText()
    {
        _searchText = "";
    }

    public int GetFriendsCount()
    {
        return _counts.friends;
    }

    public int GetPendingCount()
    {
        return _counts.pending;
    }

    public int GetIncomingCount()
    {
        return _counts.incoming;
    }

    public async Task<FriendInviteCountsDto> LoadCounts()
    {
        _counts = await _httpService.GetFriendInviteCounts();
        return _counts;
    }

    public async Task<List<FriendRelationDto>> GetFriends()
    {
        return await _httpService.GetFriends(_searchText);
    }

    public async Task<List<FriendRelationDto>> GetPendingSentInvites()
    {
        return await _httpService.GetPendingFriendInvites(_searchText);
    }

    public async Task<List<FriendRelationDto>> GetPendingReceivedInvites()
    {
        return await _httpService.GetIncomingFriendInvites(_searchText);
    }

    public async Task<List<FriendSearchUserDto>> SearchUsers()
    {
        if (string.IsNullOrEmpty(_searchText))
        {
            return new List<FriendSearchUserDto>();
        }
        return await _httpService.SearchUsers(_searchText);
    }

    public async Task SendFriendInvite(string userId)
    {
        await _httpService.SendFriendInvite(userId);
    }

    public async Task AcceptFriendInvite(string friendInviteId)
    {
        await _httpService.AcceptFriendInvite(friendInviteId);
    }

    public async Task RejectFriendInvite(string friendInviteId)
    {
        await _httpService.RejectFriendInvite(friendInviteId);
    }

    public async Task RemoveFriendInvite(string friendInviteId)
    {
        await _httpService.RemoveFriendInvite(friendInviteId);
    }

    public async Task CancelFriendInvite(string friendInviteId)
    {
        await _httpService.CancelFriendInvite(friendInviteId);
    }
}