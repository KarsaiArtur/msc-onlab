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

    //can delete
    public async Task<List<IHCustomObject>> ListCustomObjects2()
    {
        var body = new PageRequest { page = 1 };

        byte[] zipData = await _apiService.PostBytes("/model/list/custom-objects", body);

        Dictionary<string, Texture2D> previews = new();
        List<IHCustomObject> metadata = new();

        using (MemoryStream ms = new MemoryStream(zipData))
        using (ZipArchive archive = new ZipArchive(ms))
        {
            foreach (ZipArchiveEntry entry in archive.Entries)
            {
                if (entry.FullName == "metadata.json")
                {
                    using var stream = entry.Open();
                    using var reader = new StreamReader(stream);

                    string json = reader.ReadToEnd();
                    metadata = JsonHelper.FromJson<IHCustomObject>(json).ToList();
                }
                else
                {
                    using var stream = entry.Open();
                    using var mem = new MemoryStream();
                    stream.CopyTo(mem);

                    Texture2D tex = new Texture2D(2, 2);
                    tex.LoadImage(mem.ToArray());

                    string id = Path.GetFileNameWithoutExtension(entry.FullName);
                    previews[id] = tex;
                }
            }
        }

        foreach (var obj in metadata)
        {
            if (previews.TryGetValue(obj._id, out var preview))
            {
                obj.imageSprite = Sprite.Create(
                    preview,
                    new Rect(0, 0, preview.width, preview.height),
                    new Vector2(0.5f, 0.5f));
            }
        }

        return metadata;
    }

    public Task<List<IHCustomObject>> ListCustomObjects() => _apiService.Get<List<IHCustomObject>>("/model/list/custom-objects");

    public async Task<Sprite> LoadCustomObjectPreview(string customObjectId)
    {
        var texture = await _apiService.GetTexture(
            $"/model/custom-object/{customObjectId}/photo"
        );

        return Sprite.Create(
            texture,
            new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f)
        );
    }

    public async Task<IHCustomObject> GetCustomObjectData(string customObjectId)
    {
        byte[] zipData = await _apiService.GetBytes($"/model/custom-object/{customObjectId}");

        IHCustomObject metadata = null;
        Texture2D preview = null;

        using (MemoryStream ms = new MemoryStream(zipData))
        using (ZipArchive archive = new ZipArchive(ms))
        {
            foreach (ZipArchiveEntry entry in archive.Entries)
            {
                if (entry.FullName == "metadata.json")
                {
                    using var stream = entry.Open();
                    using var reader = new StreamReader(stream);

                    string json = reader.ReadToEnd();
                    metadata = JsonUtility.FromJson<IHCustomObject>(json);
                }
                else
                {
                    using var stream = entry.Open();
                    using var mem = new MemoryStream();
                    stream.CopyTo(mem);

                    preview = new Texture2D(2, 2);
                    preview.LoadImage(mem.ToArray());
                }
            }
        }

        if (metadata != null && preview != null)
        {
            metadata.imageSprite = Sprite.Create(
                preview,
                new Rect(0, 0, preview.width, preview.height),
                new Vector2(0.5f, 0.5f));
        }

        return metadata;
    }

    public Task<byte[]> LoadGlb(string customObjectId) => _apiService.GetBytes($"/model/get-glb/{customObjectId}");

    public Task<IHCustomObject> EditScale(string customObjectId, Vector3Data editScale) => _apiService.Post<IHCustomObject>($"/model/edit-scale/{customObjectId}", editScale);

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
    public async Task<TutorialAccessLevel> ToggleTutorialAccessLevel(string tutorialId, string userId)
    {
        try 
        {
            var accessLevel = await _apiService.Post<string>($"/tutorial-sharing/{tutorialId}/access-level/{userId}", null);
            return Enum.Parse<TutorialAccessLevel>(accessLevel);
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

    public Task<List<IHTutorialTimeLeaderboardItem>> GetTutorialTimeLeaderboard(string tutorialId) => _apiService.Get<List<IHTutorialTimeLeaderboardItem>>($"/tutorial-time/leaderboard/{tutorialId}");

    public Task<IHTutorialTimeCompareItem> GetTutorialTimegetComparisonOwn(string tutorialId) => _apiService.Get<IHTutorialTimeCompareItem>($"/tutorial-time/comparison/me/{tutorialId}");

    public Task<IHTutorialTimeCompareItem> GetTutorialTimegetComparisonBest(string tutorialId) => _apiService.Get<IHTutorialTimeCompareItem>($"/tutorial-time/comparison/best/{tutorialId}");

    public Task<IHTutorialTimeMedian> GetTutorialTimegetComparisonMedian(string tutorialId) => _apiService.Get<IHTutorialTimeMedian>($"/tutorial-time/comparison/median/{tutorialId}");
}