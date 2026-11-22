using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using GLTFast;
using UnityEngine;
using UnityEngine.Networking;
using static Objloader;

public class HttpClientService : IHttpClientService
{
    private readonly IApiService _apiService;

    public HttpClientService(IApiService apiService)
    {
        _apiService = apiService;
    }

    public Task<TutorialData> UploadTutorialZip(byte[] zipBytes)
        => _apiService.PostMultipart<TutorialData>(
            "/tutorial/update",
            new List<IMultipartFormSection>
            {
                new MultipartFormFileSection(
                    "file",
                    zipBytes,
                    "tutorial_update.zip",
                    "application/zip")
            });

    public async Task<string> Login(string username, string password)
    {
        var response = await _apiService.Post<LoginResponse>(
            "/user/auth/login",
            new LoginRequest
            {
                userName = username,
                password = password
            });

        return response.accessToken;
    }

    public Task<GetLoggedInUserResponse> GetLoggedInUser() => _apiService.Get<GetLoggedInUserResponse>("/user");

    public async Task<List<TutorialListItemDto>> GetUploadedTutorials()
    {
        try 
        {
            return await _apiService.Get<List<TutorialListItemDto>>("/tutorial/get-tutorials");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Error fetching uploaded tutorials: {ex.Message}");
            return await Task.FromResult(new List<TutorialListItemDto>());
        }
    }

    public async Task<List<TutorialListItemDto>> ListTutorialsForUser()
    {
        try 
        {
            return await _apiService.Get<List<TutorialListItemDto>>("/tutorial/list-tutorials-for-user");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Error fetching users tutorials: {ex.Message}");
            return await Task.FromResult(new List<TutorialListItemDto>());
        }
    }

    public async Task<List<TutorialListItemDto>> ListAddedTutorialsForUser()
    {
        try 
        {
            return await _apiService.Get<List<TutorialListItemDto>>("/tutorial/user-tutorial-library/list-added-tutorials");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Error fetching added tutorials: {ex.Message}");
            return await Task.FromResult(new List<TutorialListItemDto>());
        }
    }

    public Task AddTutorialToLibrary(string tutorialId) => _apiService.Post<object>($"/tutorial/user-tutorial-library/add/{tutorialId}", null);

    public Task UnaddTutorialFromLibrary(string tutorialId) => _apiService.Delete($"/tutorial/user-tutorial-library/unadd/{tutorialId}");

    public Task<TutorialListItemDto> GetUploadedTutorial(string tutorialId) => _apiService.Get<TutorialListItemDto>($"/tutorial/get-tutorial/{tutorialId}");

    public Task<byte[]> DownloadTutorialZip(string tutorialId) => _apiService.GetBytes($"/tutorial/load/{tutorialId}");

    public Task<bool> ToggleTutorialPublished(string tutorialId) => _apiService.Post<bool>($"/tutorial/toggle-published/{tutorialId}", null);

    public async Task<Sprite> LoadTutorialPreview(string tutorialId)
    {
        try 
        {
            var texture = await _apiService.GetTexture($"/tutorial/{tutorialId}/preview-image");
            return Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f)
            );
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Error fetching added tutorials: {ex.Message}");
            return null;
        }
    }

    public async Task<byte[]> LoadTutorialPreviewBytes(string tutorialId)
    {
        try 
        {
            return await _apiService.GetBytes($"/tutorial/{tutorialId}/preview-image");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Error fetching added tutorials: {ex.Message}");
            return null;
        }
    }

    public Task ShareTutorialWithUser(string tutorialId, string userId) => _apiService.Post<object>($"/tutorial-sharing/{tutorialId}/share/{userId}", null);
    public async Task<AccessLevel> ToggleTutorialAccessLevel(string tutorialId, string userId)
    {
        try 
        {
            var accessLevel = await _apiService.Post<string>($"/tutorial-sharing/{tutorialId}/access-level/{userId}", null);
            return Enum.Parse<AccessLevel>(accessLevel);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Error toggling tutorial access level: {ex.Message}");
            throw;
        }
    }
    public Task<List<TutorialSharedUserDto>> ListSharedUsersForTutorial(string tutorialId) => _apiService.Get<List<TutorialSharedUserDto>>($"/tutorial-sharing/{tutorialId}/users");
    public Task RemoveTutorialShare(string tutorialId, string userId) => _apiService.Delete($"/tutorial-sharing/{tutorialId}/share/{userId}");

    public async Task SendFriendInvite(string toUserId)
    {
        var request = new SendFriendInviteRequest { toUserId = toUserId };
        try
        {
            await _apiService.Post<FriendInviteDto>("/friend/send-invite", request);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Error sending friend invite: {ex.Message}");
            return;
        }
    }

    public async Task AcceptFriendInvite(string friendInviteId)
    {
        try
        {
            await _apiService.Post<FriendInviteDto>($"/friend/accept-invite/{friendInviteId}", null);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Error accepting friend invite: {ex.Message}");
            return;
        }
    }

    public async Task RejectFriendInvite(string friendInviteId)
    {
        try
        {
            await _apiService.Post<object>($"/friend/reject-invite/{friendInviteId}", null);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Error rejecting friend invite: {ex.Message}");
            return;
        }
    }

    public async Task RemoveFriendInvite(string friendInviteId)
    {
        try
        {
            await _apiService.Delete($"/friend/remove/{friendInviteId}");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Error removing friend: {ex.Message}");
            return;
        }
    }

    public async Task CancelFriendInvite(string friendInviteId)
    {
        try
        {
            await _apiService.Delete($"/friend/cancel/{friendInviteId}");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Error cancelling friend invite: {ex.Message}");
            return;
        }
    }

    public async Task<List<FriendRelationDto>> GetFriends(string searchText)
    {
        try
        {
            var encodedSearchText = UnityWebRequest.EscapeURL(searchText ?? "");
            return await _apiService.Get<List<FriendRelationDto>>($"/friend/get-friends?searchText={encodedSearchText}");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Error getting friends: {ex.Message}");
            return await Task.FromResult(new List<FriendRelationDto>());
        }
    }

    public async Task<List<FriendRelationDto>> GetPendingFriendInvites(string searchText)
    {
        try
        {
            var encodedSearchText = UnityWebRequest.EscapeURL(searchText ?? "");
            return await _apiService.Get<List<FriendRelationDto>>($"/friend/get-pending-invites?searchText={encodedSearchText}");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Error getting pending friend invites: {ex.Message}");
            return await Task.FromResult(new List<FriendRelationDto>());
        }
    }

    public async Task<List<FriendRelationDto>> GetIncomingFriendInvites(string searchText)
    {
        try
        {
            var encodedSearchText = UnityWebRequest.EscapeURL(searchText ?? "");
            return await _apiService.Get<List<FriendRelationDto>>($"/friend/get-incoming-invites?searchText={encodedSearchText}");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Error getting incoming friend invites: {ex.Message}");
            return await Task.FromResult(new List<FriendRelationDto>());
        }
    }

    public async Task<List<CachedUserData>> SearchFriends(string searchText)
    {
        try
        {
            var encodedSearchText = UnityWebRequest.EscapeURL(searchText ?? "");
            return await _apiService.Get<List<CachedUserData>>($"/friend/search-friends?searchText={encodedSearchText}");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Error searching friends: {ex.Message}");
            return await Task.FromResult(new List<CachedUserData>());
        }
    }

    public async Task<List<FriendSearchUserDto>> SearchUsers(string searchText)
    {
        try
        {
            var encodedSearchText = UnityWebRequest.EscapeURL(searchText ?? "");
            return await _apiService.Get<List<FriendSearchUserDto>>($"/user/search-users?searchText={encodedSearchText}");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Error searching users: {ex.Message}");
            return await Task.FromResult(new List<FriendSearchUserDto>());
        }
    }

    public async Task<FriendInviteCountsDto> GetFriendInviteCounts()
    {
        try
        {
            return await _apiService.Get<FriendInviteCountsDto>("/friend/get-invite-counts");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Error getting friend invite counts: {ex.Message}");
            return await Task.FromResult(new FriendInviteCountsDto());
        }
    }

    public async Task UpdateProfile(UpdateProfileRequestDto request)
    {
        await _apiService.Post<object>("/user", request);
    }

    public async Task<UserStatisticsDto> GetUserTutorialsStatistics()
    {
        try
        {
            return await _apiService.Get<UserStatisticsDto>("/user/tutorial-statistics");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Error getting user tutorials statistics: {ex.Message}");
            return await Task.FromResult(new UserStatisticsDto());
        }
    }

    public Task<TutorialTimeData> UploadTutorialTime(TutorialTimeData tutorialTime) => _apiService.Post<TutorialTimeData>("/tutorial-time/upload", tutorialTime);

    public Task<TutorialTimeData> GetTutorialTime(string tutorialTimeId) => _apiService.Get<TutorialTimeData>($"/tutorial-time/{tutorialTimeId}");

    public Task<TaskTimeData> UploadTaskTime(TaskTimeData taskTime) => _apiService.Post<TaskTimeData>("/task-time/upload", taskTime);

    public Task<TaskTimeData> GetTaskTime(string taskTimeId) => _apiService.Get<TaskTimeData>($"/task-time/{taskTimeId}");

    public Task<List<TutorialTimeLeaderboardItemDto>> GetTutorialTimeLeaderboard(string tutorialId) => _apiService.Get<List<TutorialTimeLeaderboardItemDto>>($"/tutorial-time/leaderboard/{tutorialId}");

    public Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonOwn(string tutorialId) => _apiService.Get<TutorialTimeCompareItemDto>($"/tutorial-time/comparison/me/{tutorialId}");

    public Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonBest(string tutorialId) => _apiService.Get<TutorialTimeCompareItemDto>($"/tutorial-time/comparison/best/{tutorialId}");

    public Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonMedian(string tutorialId) => _apiService.Get<TutorialTimeCompareItemDto>($"/tutorial-time/comparison/median/{tutorialId}");

    public Task<TutorialTimeCompareItemDto> GetTutorialTimeComparisonById(string tutorialTimeId) => _apiService.Get<TutorialTimeCompareItemDto>($"/tutorial-time/comparison/by-id/{tutorialTimeId}");

    public Task<bool> SetTutorialFinalized(string tutorialId, bool isFinalized) => _apiService.Post<bool>($"/tutorial/set-finalized/{tutorialId}", new { isFinalized });

    public async Task<string> GetTutorialGuide(string tutorialId)
    {
        try
        {
            var response = await _apiService.Get<TutorialGuideDto>($"/tutorial-guide/{tutorialId}");
            return response.guideText;
        }
        catch (Exception e)
        {
            if (e.Message.Contains("404"))
                return null;

            throw;
        }
    }

    public Task<List<CustomObjectListItemDto>> ListCustomObjects()
    {
        return _apiService.Get<List<CustomObjectListItemDto>>("/model/list/custom-objects");
    }

    public Task<List<CustomObjectListItemDto>> ListCustomObjectsForUser()
    {
        return _apiService.Get<List<CustomObjectListItemDto>>("/model/list/my-custom-objects");
    }

    public Task<CustomObjectListItemDto> GetCustomObjectById(string customObjectId)
    {
        return _apiService.Get<CustomObjectListItemDto>($"/model/custom-object/{customObjectId}/details");
    }

    public async Task<Sprite> LoadCustomObjectPreview(string customObjectId)
    {
        var texture = await _apiService.GetTexture($"/model/custom-object/{customObjectId}/photo");

        return Sprite.Create(
            texture,
            new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f)
        );
    }

    public Task<byte[]> LoadCustomObjectGlb(string customObjectId)
    {
        return _apiService.GetBytes($"/model/get-custom-object-glb/{customObjectId}");
    }

    public Task<CustomObjectListItemDto> EditScale(string customObjectId, Vector3Data editScale)
    {
        return _apiService.Post<CustomObjectListItemDto>($"/model/edit-scale/{customObjectId}", editScale);
    }

    public Task<bool> ToggleCustomObjectPublished(string customObjectId)
    {
        return _apiService.Post<bool>($"/model/custom-object/{customObjectId}/toggle-published", null);
    }

    public Task<List<CustomObjectListItemDto>> ListAddedCustomObjectsForUser()
    {
        return _apiService.Get<List<CustomObjectListItemDto>>("/custom-object/library");
    }

    public async Task AddCustomObjectToLibrary(string customObjectId)
    {
        await _apiService.Post<object>($"/custom-object/library/{customObjectId}", null);
    }

    public Task UnaddCustomObjectFromLibrary(string customObjectId)
    {
        return _apiService.Delete($"/custom-object/library/{customObjectId}");
    }

    public Task<UserCustomObjectLibraryDto> UpdateCustomObjectScalePresets(string customObjectId, UpdateCustomObjectScalePresetsRequestDto request)
    {
        return _apiService.Post<UserCustomObjectLibraryDto>(
            $"/custom-object/library/{customObjectId}/scale-presets",
            request
        );
    }

    public async Task ShareCustomObjectWithUser(string customObjectId, string userId)
    {
        await _apiService.Post<object>($"/custom-object/sharing/{customObjectId}/{userId}", null);
    }

    public async Task<AccessLevel> ToggleCustomObjectAccessLevel(string customObjectId, string userId)
    {
        var accessLevel = await _apiService.Post<string>(
            $"/custom-object/sharing/{customObjectId}/{userId}/toggle-access",
            null
        );

        return Enum.Parse<AccessLevel>(accessLevel);
    }

    public Task<List<CustomObjectSharedUserDto>> ListSharedUsersForCustomObject(string customObjectId)
    {
        return _apiService.Get<List<CustomObjectSharedUserDto>>($"/custom-object/sharing/{customObjectId}/users");
    }

    public Task RemoveCustomObjectShare(string customObjectId, string userId)
    {
        return _apiService.Delete($"/custom-object/sharing/{customObjectId}/{userId}");
    }

    public Task<List<CustomObjectListItemDto>> ListCustomObjectsForEditor()
    {
        return _apiService.Get<List<CustomObjectListItemDto>>("/model/list/my-custom-objects-for-editor");
    }

    public async Task<PartyInviteData> SendPartyInvite(SendPartyInviteRequest request)
    {
        return await _apiService.Post<PartyInviteData>("/party-invite/send-invite", request);
    }

    public async Task AcceptPartyInvite(string partyInviteId)
    {
        await _apiService.Post<object>($"/party-invite/accept-invite/{partyInviteId}", null);
    }

    public async Task RejectPartyInvite(string partyInviteId)
    {
        await _apiService.Post<object>($"/party-invite/reject-invite/{partyInviteId}", null);
    }

    public async Task<List<PartyInviteDto>> GetPartyInvites()
    {
        return await _apiService.Get<List<PartyInviteDto>>("/party-invite/get-invites");
    }
    public async Task<List<FriendForInviteDto>> GetFriendsForInvite(string partyCode, string tutorialId, string searchText)
    {
        return await _apiService.Get<List<FriendForInviteDto>>(
            $"/party-invite/get-friends-for-invite" +
            $"?partyCode={Uri.EscapeDataString(partyCode ?? "")}" +
            $"&tutorialId={Uri.EscapeDataString(tutorialId ?? "")}" +
            $"&searchText={Uri.EscapeDataString(searchText ?? "")}"
        );
    }
}