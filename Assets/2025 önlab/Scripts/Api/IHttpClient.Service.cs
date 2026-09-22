using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public interface IHttpClientService
{
    Task<List<IHCustomObject>> ListCustomObjects();
    Task<IHCustomObject> GetCustomObjectData(string customObjectId);
    Task<byte[]> LoadGlb(string customObjectId);
    Task<IHCustomObject> EditScale(string customObjectId, Vector3Data editScale);

    Task UploadTutorialZip(byte[] zipBytes);
    Task<string> Login(string username, string password);
    Task<GetLoggedInUserResponse> GetLoggedInUser();

    Task<List<TutorialData>> GetUploadedTutorials();
    Task<byte[]> DownloadTutorialZip(string tutorialId);

    Task SendFriendInvite(string userName);
    Task AcceptFriendInvite(string friendInviteId);
    Task RejectFriendInvite(string friendInviteId);
    Task RemoveFriend(string friendInviteId);
    Task<GetFriendRequestsResponse> GetFriendRequests();
    Task<GetFriendsResponse> GetFriends();
}