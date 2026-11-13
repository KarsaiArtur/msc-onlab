using System.Collections.Generic;
using System.Threading.Tasks;

public class GetPartyInviteDataUsecase
{
    private readonly IPartyService _partyService;

    public GetPartyInviteDataUsecase(IPartyService partyService)
    {
        _partyService = partyService;
    }

    public async Task<List<PartyInviteDto>> GetPartyInvites()
    {
        return await _partyService.GetPartyInvites();
    }

    public async Task<List<FriendForInviteDto>> GetFriendsForInvite()
    {
        return await _partyService.GetFriendsForInvite();
    }
}