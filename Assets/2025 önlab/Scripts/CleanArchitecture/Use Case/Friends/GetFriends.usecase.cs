using System.Collections.Generic;
using System.Threading.Tasks;

public class GetFriendsUsecase
{
    private readonly IFriendsService _service;
    public GetFriendsUsecase(IFriendsService service)
    {
        _service = service;
    }

    public Task<List<FriendDto>> GetFriends()
    {
        return _service.GetFriends();
    }
}