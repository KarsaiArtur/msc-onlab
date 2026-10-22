using System.Collections.Generic;
using System.Threading.Tasks;

public class GetFriendRelationsUsecase
{
    private readonly IFriendsService _friendsService;

    public GetFriendRelationsUsecase(IFriendsService friendsService)
    {
        _friendsService = friendsService;
    }

    public async Task<List<FriendRelationDto>> GetFriends()
    {
        return await _friendsService.GetFriends();
    }

    public async Task<List<FriendRelationDto>> GetPendingSentInvites()
    {
        return await _friendsService.GetPendingSentInvites();
    }

    public async Task<List<FriendRelationDto>> GetPendingReceivedInvites()
    {
        return await _friendsService.GetPendingReceivedInvites();
    }
}