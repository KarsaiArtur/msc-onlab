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

    public async Task<List<IHCustomObject>> ListCustomObjects()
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
            if (previews.TryGetValue(obj.id, out var preview))
            {
                obj.imageSprite = Sprite.Create(
                    preview,
                    new Rect(0, 0, preview.width, preview.height),
                    new Vector2(0.5f, 0.5f));
            }
        }

        return metadata;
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

    public Task UploadTutorialZip(byte[] zipBytes)
        => _apiService.PostMultipart<object>(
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

    public Task<List<TutorialData>> GetUploadedTutorials() => _apiService.Get<List<TutorialData>>("/tutorial/get-tutorials");

    public Task<byte[]> DownloadTutorialZip(string tutorialId) => _apiService.GetBytes($"/tutorial/load/{tutorialId}");

    public Task SendFriendInvite(string userName) => _apiService.Post<object>("/friend/send-invite", new SendFriendInviteRequest{userName = userName});

    public Task AcceptFriendInvite(string friendInviteId) => _apiService.Post<object>($"/friend/accept-invite/{friendInviteId}", null);

    public Task RejectFriendInvite(string friendInviteId) => _apiService.Post<object>($"/friend/reject-invite/{friendInviteId}", null);

    public Task RemoveFriend(string userId) => _apiService.Post<object>($"/friend/remove/{userId}", null);

    public Task<GetFriendRequestsResponse> GetFriendRequests() => _apiService.Get<GetFriendRequestsResponse>("/friend/get-friend-requests");

    public Task<GetFriendsResponse> GetFriends() => _apiService.Get<GetFriendsResponse>("/friend/get-friends");
}