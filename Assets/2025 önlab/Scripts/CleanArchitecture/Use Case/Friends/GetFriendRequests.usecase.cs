using System.Collections.Generic;
using System.Threading.Tasks;

public class GetFriendRequestsUsecase
{
    private readonly IFriendsService _service;
    public GetFriendRequestsUsecase(IFriendsService service)
    {
        _service = service;
    }

    public Task<List<FriendRequestDto>> GetFriendRequests()
    {
        return _service.GetFriendRequests();
    }
}