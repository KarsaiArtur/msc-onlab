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
            Debug.LogError($"Error fetching uploaded tutorials: {ex.Message}");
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
            Debug.LogError($"Error fetching users tutorials: {ex.Message}");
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
            Debug.LogError($"Error fetching added tutorials: {ex.Message}");
            return await Task.FromResult(new List<TutorialListItemDto>());
        }
    }

    public Task AddTutorialToLibrary(string tutorialId) => _apiService.Post<object>($"/tutorial/user-tutorial-library/add/{tutorialId}", null);

    public Task UnaddTutorialFromLibrary(string tutorialId) => _apiService.Delete($"/tutorial/user-tutorial-library/unadd/{tutorialId}");

    public Task<TutorialListItemDto> GetUploadedTutorial(string tutorialId) => _apiService.Get<TutorialListItemDto>($"/tutorial/get-tutorial/{tutorialId}");

    public Task<byte[]> DownloadTutorialZip(string tutorialId) => _apiService.GetBytes($"/tutorial/load/{tutorialId}");

    public Task SendFriendInvite(string userName) => _apiService.Post<object>("/friend/send-invite", new SendFriendInviteRequest{userName = userName});

    public Task AcceptFriendInvite(string friendInviteId) => _apiService.Post<object>($"/friend/accept-invite/{friendInviteId}", null);

    public Task RejectFriendInvite(string friendInviteId) => _apiService.Post<object>($"/friend/reject-invite/{friendInviteId}", null);

    public Task RemoveFriend(string userId) => _apiService.Post<object>($"/friend/remove/{userId}", null);

    public Task<GetFriendRequestsResponse> GetFriendRequests() => _apiService.Get<GetFriendRequestsResponse>("/friend/get-friend-requests");

    public Task<GetFriendsResponse> GetFriends() => _apiService.Get<GetFriendsResponse>("/friend/get-friends");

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
            Debug.LogError($"Error fetching added tutorials: {ex.Message}");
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
            Debug.LogError($"Error fetching added tutorials: {ex.Message}");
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
            Debug.LogError($"Error toggling tutorial access level: {ex.Message}");
            throw; // Rethrow the exception to let the caller handle it if needed
        }
    }
    public Task<List<TutorialSharedUserDto>> ListSharedUsersForTutorial(string tutorialId) => _apiService.Get<List<TutorialSharedUserDto>>($"/tutorial-sharing/{tutorialId}/users");
    public Task RemoveTutorialShare(string tutorialId, string userId) => _apiService.Delete($"/tutorial-sharing/{tutorialId}/share/{userId}");
    public async Task<List<CachedUserData>> SearchFriends(string searchText)
    {
        try
        {
            var encodedSearchText = UnityWebRequest.EscapeURL(searchText);
            return await _apiService.Get<List<CachedUserData>>($"/friend/search?searchText={encodedSearchText}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error searching friends: {ex.Message}");
            throw;
        }
    }

    public Task<TutorialTimeData> UploadTutorialTime(TutorialTimeData tutorialTime) => _apiService.Post<TutorialTimeData>("/tutorial-time/upload", tutorialTime);

    public Task<TutorialTimeData> GetTutorialTime(string tutorialTimeId) => _apiService.Get<TutorialTimeData>($"/tutorial-time/{tutorialTimeId}");

    public Task<TaskTimeData> UploadTaskTime(TaskTimeData taskTime) => _apiService.Post<TaskTimeData>("/task-time/upload", taskTime);

    public Task<TaskTimeData> GetTaskTime(string taskTimeId) => _apiService.Get<TaskTimeData>($"/task-time/{taskTimeId}");

    public Task<List<IHTutorialTimeLeaderboardItem>> GetTutorialTimeLeaderboard(string tutorialId) => _apiService.Get<List<IHTutorialTimeLeaderboardItem>>($"/tutorial-time/leaderboard/{tutorialId}");
}