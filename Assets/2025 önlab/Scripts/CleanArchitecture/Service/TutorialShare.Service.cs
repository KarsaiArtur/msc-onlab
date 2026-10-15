using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class TutorialShareService : ITutorialShareService
{
    private readonly IHttpClientService _httpClientService;
    private readonly Repository<TutorialSharedUserDto> _sharedUsersRepository;
    private string searchText = "";

    public TutorialShareService(IHttpClientService httpClientService, Repository<TutorialSharedUserDto> sharedUsersRepository)
    {
        _httpClientService = httpClientService;
        _sharedUsersRepository = sharedUsersRepository;
    }

    public async Task ShareWith(string tutorialId, string userId)
    {
        await _httpClientService.ShareTutorialWithUser(tutorialId, userId);

        await ListSharedUsersForTutorial(tutorialId);
    }

    public async Task<TutorialAccessLevel> ToggleAccessLevel(string tutorialId, string userId)
    {
        var accessLevel = await _httpClientService.ToggleTutorialAccessLevel(tutorialId, userId);
       _sharedUsersRepository.UpdateByFilter(item =>
        {
            if (item.user._id == userId)
                item.accessLevel = accessLevel;

            return item;
        });

        return accessLevel;
    }

    public async Task<List<TutorialSharedUserDto>> ListSharedUsersForTutorial(string tutorialId)
    {
        var users = await _httpClientService.ListSharedUsersForTutorial(tutorialId);


        _sharedUsersRepository.ClearItems();
        _sharedUsersRepository.AddItems(users);

        return _sharedUsersRepository.GetItems();
    }

    public async Task RemoveShare(string tutorialId, string userId)
    {
        await _httpClientService.RemoveTutorialShare(tutorialId, userId);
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

    public List<TutorialSharedUserDto> GetSharedUsers()
    {
        return _sharedUsersRepository.GetItems();
    }
}