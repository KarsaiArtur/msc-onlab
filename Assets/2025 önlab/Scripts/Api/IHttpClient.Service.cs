using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public interface IHttpClientService
{
    Task<List<IHCustomObject>> ListCustomObjects();
    Task<Sprite> LoadCustomObjectPreview(string customObjectId);
    Task<IHCustomObject> GetCustomObjectData(string customObjectId);
    Task<byte[]> LoadGlb(string customObjectId);
    Task<IHCustomObject> EditScale(string customObjectId, Vector3Data editScale);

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
    Task<TutorialAccessLevel> ToggleTutorialAccessLevel(string tutorialId, string userId);
    Task<List<TutorialSharedUserDto>> ListSharedUsersForTutorial(string tutorialId);
    Task RemoveTutorialShare(string tutorialId, string userId);

    Task UpdateProfile(UpdateProfileRequestDto request);
    Task<UserStatisticsDto> GetUserTutorialsStatistics();

    Task<TutorialTimeData> UploadTutorialTime(TutorialTimeData tutorialTime);
    Task<TutorialTimeData> GetTutorialTime(string tutorialTimeId);
    Task<TaskTimeData> UploadTaskTime(TaskTimeData taskTime);
    Task<TaskTimeData> GetTaskTime(string taskTimeId);
    Task<List<IHTutorialTimeLeaderboardItem>> GetTutorialTimeLeaderboard(string tutorialId);
    Task<IHTutorialTimeCompareItem> GetTutorialTimegetComparisonOwn(string tutorialId);
    Task<IHTutorialTimeCompareItem> GetTutorialTimegetComparisonBest(string tutorialId);
    Task<IHTutorialTimeMedian> GetTutorialTimegetComparisonMedian(string tutorialId);
}