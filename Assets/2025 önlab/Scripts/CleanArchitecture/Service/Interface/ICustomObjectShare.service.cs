using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICustomObjectShareService
{
    Task ShareWith(string customObjectId, string userId);
    Task<TutorialAccessLevel> ToggleAccessLevel(string customObjectId, string userId);
    Task<List<CustomObjectSharedUserDto>> ListSharedUsersForCustomObject(string customObjectId);
    Task RemoveShare(string customObjectId, string userId);

    Task<List<CachedUserData>> SearchFriends();
    void SetSearchText(string searchText);
    List<CustomObjectSharedUserDto> GetSharedUsers();
}