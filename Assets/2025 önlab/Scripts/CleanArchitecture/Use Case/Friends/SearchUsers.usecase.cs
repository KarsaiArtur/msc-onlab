using System.Collections.Generic;
using System.Threading.Tasks;

public class SearchUsersUsecase
{
    private readonly IFriendsService _friendsService;

    public SearchUsersUsecase(IFriendsService friendsService)
    {
        _friendsService = friendsService;
    }

    public Task<List<FriendSearchUserDto>> SearchUsers()
    {
        return _friendsService.SearchUsers();
    }
}