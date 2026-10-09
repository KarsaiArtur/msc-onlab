using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public interface IHttpClientService
{
    Task<List<IHCustomObject>> ListCustomObjects();
    Task<IHCustomObject> GetCustomObjectData(string customObjectId);
    Task<byte[]> LoadGlb(string customObjectId);
    Task<IHCustomObject> EditScale(string customObjectId, Vector3Data editScale);

    Task<TutorialData> UploadTutorialZip(byte[] zipBytes);
    Task<string> Login(string username, string password);
    Task<GetLoggedInUserResponse> GetLoggedInUser();

    Task<List<TutorialListItemDto>> GetUploadedTutorials();
    Task<List<TutorialListItemDto>> ListTutorialsForUser();
    Task<List<TutorialListItemDto>> ListAddedTutorialsForUser();
    Task AddTutorialToLibrary(string tutorialId);
    Task UnaddTutorialFromLibrary(string tutorialId);
    Task<TutorialListItemDto> GetUploadedTutorial(string tutorialId);
    Task<byte[]> DownloadTutorialZip(string tutorialId);

    Task SendFriendInvite(string userName);
    Task AcceptFriendInvite(string friendInviteId);
    Task RejectFriendInvite(string friendInviteId);
    Task RemoveFriend(string friendInviteId);
    Task<GetFriendRequestsResponse> GetFriendRequests();
    Task<GetFriendsResponse> GetFriends();
    Task<bool> ToggleTutorialPublished(string tutorialId);
}