using System.Collections.Generic;
using System.Threading.Tasks;

public class CustomObjectShareService : ICustomObjectShareService
{
    private readonly IHttpClientService _httpClientService;
    private readonly Repository<CustomObjectSharedUserDto> _sharedUsersRepository;
    private string searchText = "";

    public CustomObjectShareService(IHttpClientService httpClientService, Repository<CustomObjectSharedUserDto> sharedUsersRepository)
    {
        _httpClientService = httpClientService;
        _sharedUsersRepository = sharedUsersRepository;
    }

    public async Task ShareWith(string customObjectId, string userId)
    {
        await _httpClientService.ShareCustomObjectWithUser(customObjectId, userId);

        await ListSharedUsersForCustomObject(customObjectId);
    }

    public async Task<TutorialAccessLevel> ToggleAccessLevel(string customObjectId, string userId)
    {
        var accessLevel = await _httpClientService.ToggleCustomObjectAccessLevel(customObjectId, userId);

        _sharedUsersRepository.UpdateByFilter(item =>
        {
            if (item.user._id == userId)
                item.accessLevel = accessLevel;

            return item;
        });

        return accessLevel;
    }

    public async Task<List<CustomObjectSharedUserDto>> ListSharedUsersForCustomObject(string customObjectId)
    {
        var users = await _httpClientService.ListSharedUsersForCustomObject(customObjectId);

        _sharedUsersRepository.ClearItems();
        _sharedUsersRepository.AddItems(users);

        return _sharedUsersRepository.GetItems();
    }

    public async Task RemoveShare(string customObjectId, string userId)
    {
        await _httpClientService.RemoveCustomObjectShare(customObjectId, userId);

        _sharedUsersRepository.DeleteItemById(userId);
    }

    public async Task<List<CachedUserData>> SearchFriends()
    {
        return await _httpClientService.SearchFriends(searchText);
    }

    public void SetSearchText(string searchText)
    {
        this.searchText = searchText;
    }

    public List<CustomObjectSharedUserDto> GetSharedUsers()
    {
        return _sharedUsersRepository.GetItems();
    }
}