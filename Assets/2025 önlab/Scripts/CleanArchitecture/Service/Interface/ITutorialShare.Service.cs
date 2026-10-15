using System.Collections.Generic;
using System.Threading.Tasks;

public interface ITutorialShareService
{
    Task ShareWith(string tutorialId, string userId);
    Task<TutorialAccessLevel> ToggleAccessLevel(string tutorialId, string userId);
    Task<List<TutorialSharedUserDto>> ListSharedUsersForTutorial(string tutorialId);
    Task RemoveShare(string tutorialId, string userId);
    Task<List<CachedUserData>> SearchFriends();
    void SetSearchText(string searchText);
    List<TutorialSharedUserDto> GetSharedUsers();
}