using System.Collections.Generic;
using System.Threading.Tasks;

public class SearchFriendsUsecase
{
    private readonly ITutorialShareService _tutorialShareService;

    public SearchFriendsUsecase(ITutorialShareService tutorialShareService)
    {
        _tutorialShareService = tutorialShareService;
    }

    public void SetSearchText(string searchText)
    {
        _tutorialShareService.SetSearchText(searchText);
    }

    public Task<List<CachedUserData>> SearchFriends()
    {
        return _tutorialShareService.SearchFriends();
    }
}