using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public interface IHttpClientService
{
    Task<TutorialData> UploadTutorialZip(byte[] zipBytes);
    Task<string> Login(string username, string password);
    Task<GetLoggedInUserResponse> GetLoggedInUser();

    Task<List<TutorialListItemDto>> GetUploadedTutorials();
    Task<List<TutorialListItemDto>> ListTutorialsForUser();
    Task<List<TutorialListItemDto>> ListAddedTutorialsForUser();
    Task<Sprite> LoadTutorialPreview(string tutorialId);
    Task<byte[]> LoadTutorialPreviewBytes(string tutorialId);
    Task AddTutorialToLibrary(string tutorialId);
    Task UnaddTutorialFromLibrary(string tutorialId);
    Task<TutorialListItemDto> GetUploadedTutorial(string tutorialId);
    Task<byte[]> DownloadTutorialZip(string tutorialId);

    Task SendFriendInvite(string toUserId);
    Task AcceptFriendInvite(string friendInviteId);
    Task RejectFriendInvite(string friendInviteId);
    Task RemoveFriendInvite(string friendInviteId);
    Task CancelFriendInvite(string friendInviteId);
    Task<List<FriendRelationDto>> GetFriends(string searchText);
    Task<List<FriendRelationDto>> GetPendingFriendInvites(string searchText);
    Task<List<FriendRelationDto>> GetIncomingFriendInvites(string searchText);
    Task<List<CachedUserData>> SearchFriends(string searchText);
    Task<List<FriendSearchUserDto>> SearchUsers(string searchText);
    Task<FriendInviteCountsDto> GetFriendInviteCounts();

    Task<bool> ToggleTutorialPublished(string tutorialId);
    Task ShareTutorialWithUser(string tutorialId, string userId);
    Task<AccessLevel> ToggleTutorialAccessLevel(string tutorialId, string userId);
    Task<List<TutorialSharedUserDto>> ListSharedUsersForTutorial(string tutorialId);
    Task RemoveTutorialShare(string tutorialId, string userId);

    Task UpdateProfile(UpdateProfileRequestDto request);
    Task<UserStatisticsDto> GetUserTutorialsStatistics();

    Task<TutorialTimeData> UploadTutorialTime(TutorialTimeData tutorialTime);
    Task<TutorialTimeData> GetTutorialTime(string tutorialTimeId);
    Task<TaskTimeData> UploadTaskTime(TaskTimeData taskTime);
    Task<TaskTimeData> GetTaskTime(string taskTimeId);
    Task<List<TutorialTimeLeaderboardItemDto>> GetTutorialTimeLeaderboard(string tutorialId);
    Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonOwn(string tutorialId);
    Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonBest(string tutorialId);
    Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonMedian(string tutorialId);
    Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonById(string tutorialTimeId);

    Task<bool> SetTutorialFinalized(string tutorialId, bool isFinalized);

    Task<byte[]> GetTutorialGuide(string tutorialId);

    Task<List<CustomObjectListItemDto>> ListCustomObjects();
    Task<List<CustomObjectListItemDto>> ListCustomObjectsForUser();
    Task<CustomObjectListItemDto> GetCustomObjectById(string customObjectId);
    Task<Sprite> LoadCustomObjectPreview(string customObjectId);
    Task<byte[]> LoadCustomObjectGlb(string customObjectId);
    Task<CustomObjectListItemDto> EditScale(string customObjectId, Vector3Data editScale);
    Task<bool> ToggleCustomObjectPublished(string customObjectId);

    Task<List<CustomObjectListItemDto>> ListAddedCustomObjectsForUser();
    Task AddCustomObjectToLibrary(string customObjectId);
    Task UnaddCustomObjectFromLibrary(string customObjectId);
    Task<UserCustomObjectLibraryDto> UpdateCustomObjectScalePresets(string customObjectId, UpdateCustomObjectScalePresetsRequestDto request);

    Task ShareCustomObjectWithUser(string customObjectId, string userId);
    Task<AccessLevel> ToggleCustomObjectAccessLevel(string customObjectId, string userId);
    Task<List<CustomObjectSharedUserDto>> ListSharedUsersForCustomObject(string customObjectId);
    Task RemoveCustomObjectShare(string customObjectId, string userId);

    Task<List<CustomObjectListItemDto>> ListCustomObjectsForEditor();

    Task<PartyInviteData> SendPartyInvite(SendPartyInviteRequest request);
    Task AcceptPartyInvite(string partyInviteId);
    Task RejectPartyInvite(string partyInviteId);
    Task<List<PartyInviteDto>> GetPartyInvites();
    Task<List<FriendForInviteDto>> GetFriendsForInvite(string partyCode, string tutorialId, string searchText);
}