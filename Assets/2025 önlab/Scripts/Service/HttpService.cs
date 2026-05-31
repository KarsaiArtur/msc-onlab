using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using System.Runtime.CompilerServices;
using UnityEngine.Networking;
using System.Text;
using static Objloader;
using GLTFast;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public class HttpService
{
    static private HttpService instance;
    static public HttpService Instance
    {
        get
        {
            instance ??= new HttpService();
            return instance;
        }
    }

    async Task<byte[]> Download(string url, string method, object body)
    {
        UnityWebRequest req = null;
        if (method == "POST")
        {

            string json = body != null ? JsonUtility.ToJson(body) : "{}";
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

            req = new UnityWebRequest(url, "POST")
            {
                uploadHandler = new UploadHandlerRaw(bodyRaw),
                downloadHandler = new DownloadHandlerBuffer()
            };
            req.SetRequestHeader("Content-Type", "application/json");
        }
        else
        {
            req = UnityWebRequest.Get(url);
        }

        await req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(req.error);
            return null;
        }

        return req.downloadHandler.data;
    }

    private static string ApiUrl
    {
        get
        {
            return "http://" + Variables.BackendUrl + ":" + Variables.BackendPort + "/app";
        }
    }

    public async Task<List<IHCustomObject>> ListCustomObjects()
    {
        int page = 1;
        var body = new PageRequest{ page = page };

        byte[] zipData = await Download(ApiUrl + "/model/list/custom-objects", "POST", body);

        if (zipData == null)
            return new ();

        Dictionary<string, Texture2D> previews = new Dictionary<string, Texture2D>();
        List<IHCustomObject> metadata = new ();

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

                    Texture2D tex = new Texture2D(2,2);
                    tex.LoadImage(mem.ToArray());

                    string id = Path.GetFileNameWithoutExtension(entry.FullName);

                    previews[id] = tex;
                }
            }
        }

        foreach (var obj in metadata)
        {
            Texture2D preview = previews[obj.id];

            if (preview != null)
            {
                Sprite sprite = Sprite.Create(
                    preview,
                    new Rect(0, 0, preview.width, preview.height),
                    new Vector2(0.5f, 0.5f)
                );

                obj.imageSprite = sprite;
            }
        }

        return metadata;
    }
    
    async public Task<byte[]> LoadGlb(string customObjectId)
    {
        byte[] glbData = await Download(ApiUrl + "/model/get-glb/" + customObjectId, "GET", null);
        return glbData;
    }

    async public Task<GameObject> LoadCustomObject(byte[] glbData)
    {
        var gltf = new GltfImport();

        await gltf.Load(glbData);

        GameObject customObject = new GameObject("Model");
        await gltf.InstantiateMainSceneAsync(customObject.transform);
        customObject.transform.position = Vector3.zero;

        return customObject;
    }
    
    async public Task<IHCustomObject> EditScale(string customObjectId, Scale editScale)
    {
        byte[] data = await Download(
            ApiUrl + "/model/edit-scale/" + customObjectId,
            "POST",
            editScale
        );

        if (data == null) return null;

        string json = Encoding.UTF8.GetString(data);

        IHCustomObject obj = JsonUtility.FromJson<IHCustomObject>(json);

        return obj;
    }

    public async static Task<bool> UploadTutorialZip(byte[] zipBytes)
    {
        List<IMultipartFormSection> form = new List<IMultipartFormSection>
        {
            new MultipartFormFileSection(
                "file",
                zipBytes,
                "tutorial_update.zip",
                "application/zip"
            )
        };

        using UnityWebRequest req = UnityWebRequest.Post(ApiUrl + "/model/update", form);

        var operation = req.SendWebRequest();
        while (!operation.isDone)
            await Task.Yield();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"Upload failed: {req.error}");
            Debug.LogError(req.downloadHandler.text);
            return false;
        }

        Debug.Log("Tutorial ZIP upload successful");
        return true;
    }

    public async static Task<string> Login(string username, string password)
    {
        Debug.Log($"Attempting login for user: {username}");
        var credentials = new LoginRequest
        {
            userName = username,
            password = password
        };

        string json = JsonUtility.ToJson(credentials);
        Debug.Log(ApiUrl + "/user/auth/login");

        using UnityWebRequest req =
            new UnityWebRequest(
                ApiUrl + "/user/auth/login",
                "POST"
            );

        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
        req.uploadHandler = new UploadHandlerRaw(bodyRaw);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        var operation = req.SendWebRequest();

        while (!operation.isDone)
            await Task.Yield();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"Login failed: {req.error}");
            return null;
        }

        string responseJson = req.downloadHandler.text;
        var response = JsonUtility.FromJson<LoginResponse>(responseJson);

        return response.accessToken;
    }

    public async static Task<GetLoggedInUserResponse> GetLoggedInUser(string bearerToken)
    {
        Debug.Log($"Attempting to get logged-in user information");
        using UnityWebRequest req = new UnityWebRequest(ApiUrl + "/user", "GET");

        req.downloadHandler = new DownloadHandlerBuffer();

        if (!string.IsNullOrEmpty(bearerToken))
        {
            req.SetRequestHeader("Authorization", $"Bearer {bearerToken}");
        }

        var operation = req.SendWebRequest();

        while (!operation.isDone)
            await Task.Yield();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"GetLoggedInUser failed: {req.error}");
            return null;
        }

        string responseJson = req.downloadHandler.text;
        var response = JsonUtility.FromJson<GetLoggedInUserResponse>(responseJson);

        return response;
    }

    public async static Task<List<TutorialData>> GetUploadedTutorials()
    {
        using UnityWebRequest req = UnityWebRequest.Get(ApiUrl + "/tutorial/get-tutorials");

        var operation = req.SendWebRequest();
        while (!operation.isDone)
            await Task.Yield();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"Download failed: {req.error}");
            Debug.LogError(req.downloadHandler.text);
            return null;
        }

        string json = req.downloadHandler.text;

        return JsonConvert.DeserializeObject<List<TutorialData>>(json);
    }

    public async static Task<byte[]> DownloadTutorialZip(string tutorialId)
    {
        using UnityWebRequest req = UnityWebRequest.Get(ApiUrl + $"/tutorial/load/{tutorialId}");

        var operation = req.SendWebRequest();
        while (!operation.isDone)
            await Task.Yield();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"Download failed: {req.error}");
            Debug.LogError(req.downloadHandler.text);
            return null;
        }

        return req.downloadHandler.data;
    }

    public static string SaveZipLocally(byte[] zipBytes, string tutorialId)
    {
        if (zipBytes == null || zipBytes.Length == 0)
        {
            Debug.LogError("ZIP is empty");
            return null;
        }

        var fileName = tutorialId + ".zip";

        var savesPath = Path.Combine(applicationPath, "saves");

        if (!Directory.Exists(savesPath))
            Directory.CreateDirectory(savesPath);

        string fullPath = Path.Combine(savesPath, fileName);

        File.WriteAllBytes(fullPath, zipBytes);

        Debug.Log($"ZIP saved to: {fullPath}");

        return fullPath;
    }

    public List<TutorialData> GetAllLocalSavedTutorials()
    {
        string savesPath = Path.Combine(applicationPath, "saves");

        List<TutorialData> tutorials = new List<TutorialData>();

        if (!Directory.Exists(savesPath))
            return tutorials;

        foreach (string zipFilePath in Directory.GetFiles(savesPath, "*.zip"))
        {
            try
            {
                using (FileStream zipStream = new FileStream(zipFilePath, FileMode.Open))
                using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
                {
                    ZipArchiveEntry jsonEntry = archive.Entries
                        .FirstOrDefault(e => Path.GetFileName(e.FullName).Equals("tutorial.json", StringComparison.OrdinalIgnoreCase));

                    if (jsonEntry == null)
                        continue;

                    using (StreamReader reader = new StreamReader(jsonEntry.Open()))
                    {
                        string json = reader.ReadToEnd();

                        TutorialData tutorial = JsonConvert.DeserializeObject<TutorialData>(json);

                        if (tutorial != null)
                            tutorials.Add(tutorial);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Nem sikerült beolvasni a ZIP-et: {zipFilePath}\n{ex}");
            }
        }

        return tutorials;
    }

    public static LocalTutorialBundleDto LoadLocalTutorialZip(string tutorialId)
    {
        string savesPath = Path.Combine(applicationPath, "saves");
        string zipPath = Path.Combine(savesPath, $"{tutorialId}.zip");

        if (!File.Exists(zipPath))
        {
            Debug.LogError($"ZIP nem található: {zipPath}");
            return null;
        }

        try
        {
            byte[] zipBytes = File.ReadAllBytes(zipPath);

            var parsed = ZipService.ParseZip(zipBytes);

            return new LocalTutorialBundleDto
            {
                tutorial = parsed.tutorial as TutorialData,
                tutorialObjects = parsed.tutorialObjects as List<TutorialObjectData> ?? new List<TutorialObjectData>(),
                tutorialTasks = parsed.tutorialTasks as List<TutorialTaskData> ?? new List<TutorialTaskData>(),
                targetAreas = parsed.targetAreas as List<TargetAreaData> ?? new List<TargetAreaData>()
            };
        }
        catch (Exception ex)
        {
            Debug.LogError($"Hiba a ZIP beolvasásakor: {zipPath}\n{ex}");
            return null;
        }
    }

    static String applicationPath = Application.persistentDataPath;
    //String applicationPath = Application.dataPath;

    //*******************************************************
    ///RÉGI
    /*public List<IHTutorialList> LoadTutorialTitlesFromJson()
    {
        string path = Path.Combine(applicationPath, $"JSON/tutorials.json");

        if (File.Exists(path))
        {
            using (StreamReader r = new StreamReader(path))
            {
                string json = r.ReadToEnd();
                var getTutorials = JsonConvert.DeserializeObject<GetTutorials>(json);
                return getTutorials.tutorials.Select((tutorial) => IHTutorialList.FromTutorialSimple(tutorial)).ToList();
            }
        }
        else
        {
            Debug.LogWarning($"A json fájl nem található! {path}");
            return new();
        }
    }
   
    public void SaveTutorialsToJson(List<IHTutorialList> tutorials)
    {
        string path = Path.Combine(applicationPath, $"JSON/tutorials.json");

        string dir = Path.GetDirectoryName(path);
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        var getTutorials = new GetTutorials
        {
            tutorials = tutorials
                .Select(t => IHTutorialSimple.FromTutorialList(t))
                .ToList()
        };

        string json = JsonConvert.SerializeObject(getTutorials, Formatting.Indented);

        File.WriteAllText(path, json);
    } */

    /*public List<IHTutorialList> LoadTutorials()
    {
        var tutorials = LoadTutorialTitlesFromJson();

        var localSavedTutorials = GetAllLocalSavedTutorials();

        foreach (var savedTutorial in localSavedTutorials)
        {
            var matchingTutorial = tutorials.Find((tutorial) => tutorial.id == savedTutorial.id);

            if (matchingTutorial != null)
            {
                matchingTutorial.isDownloaded = true;
                matchingTutorial.downloadedTutorial = savedTutorial;
            } 
            else
            {
                var localOnlyTutorial = new IHTutorialList();
                localOnlyTutorial.id = savedTutorial.id;
                localOnlyTutorial.title = savedTutorial.title;
                localOnlyTutorial.isLocalOnly = true;
                localOnlyTutorial.isDownloaded = true;
                localOnlyTutorial.downloadedTutorial = savedTutorial;
                tutorials.Add(localOnlyTutorial);
            }
        }

        return tutorials;
    }*/

    /// <summary>
    /// Backend API
    /// </summary>
    public IHTutorial LoadTutorialFromJsonById(string id)
    {
        string path = Path.Combine(applicationPath, $"JSON/{id}.json");

        if (File.Exists(path))
        {
            using (StreamReader r = new StreamReader(path))
            {
                string json = r.ReadToEnd();
                var tutorial = JsonConvert.DeserializeObject<IHTutorial>(json);
                return tutorial;
            }
        }
        else
        {
            throw new FileNotFoundException("A json fájl nem található!", path);
        }
    }

    /*public void SaveTutorial(IHTutorial tutorial)
    {
        var tutorials = LoadTutorialTitlesFromJson();

        SaveTutorialJson(tutorial);

        var savedTutorial = new IHTutorialList();
        savedTutorial.id = tutorial.id;
        savedTutorial.title = tutorial.title;
        tutorials.Add(savedTutorial);

        SaveTutorialsToJson(tutorials);
    }

    public IHTutorial UploadTutorial(IHTutorial tutorial)
    {
        var tutorials = LoadTutorialTitlesFromJson();

        SaveTutorialJson(tutorial);

        var savedTutorial = new IHTutorialList();
        savedTutorial.id = tutorial.id;
        savedTutorial.title = tutorial.title;
        savedTutorial.lastModifiedAt = tutorial.lastModifiedAt;
        tutorials.Add(savedTutorial);

        SaveTutorialsToJson(tutorials);

        return tutorial;
    } */

    /// <summary>
    /// Backend API
    /// </summary>
    public void SaveTutorialJson(IHTutorial tutorial)
    {
        string dir = Path.Combine(applicationPath, "JSON");

        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        string path = Path.Combine(dir, $"{tutorial.id}.json");

        string json = JsonConvert.SerializeObject(tutorial, Formatting.Indented);

        File.WriteAllText(path, json);
    }

    public void RemoveTutorialFromLocal(IHTutorial tutorial)
    {
        if (tutorial == null || string.IsNullOrWhiteSpace(tutorial.id))
        {
            Debug.LogError("RemoveTutorialFromLocal: A tutorial vagy az ID érvénytelen!");
            return;
        }

        string savesPath = Path.Combine(applicationPath, "saves");

        string zipPath = Path.Combine(savesPath, $"{tutorial.id}.zip");

        if (File.Exists(zipPath))
        {
            File.Delete(zipPath);
        }
        else
        {
            Debug.LogWarning($"Nem található törlendő ZIP: {zipPath}");
        }
    }

    public IHTutorial SaveTutorialLocal(IHTutorial tutorial)
    {
        string savesPath = Path.Combine(applicationPath, "saves");

        if (string.IsNullOrWhiteSpace(tutorial.id) || tutorial.id.Length != 24)
        {
            //tutorial.id = GenerateObjectId();
        }

        if (!Directory.Exists(savesPath))
            Directory.CreateDirectory(savesPath);

        string jsonPath = Path.Combine(savesPath, $"{tutorial.id}.json");
        string zipPath = Path.Combine(savesPath, $"{tutorial.id}.zip");


        if (File.Exists(zipPath))
            File.Delete(zipPath);

        string json = JsonConvert.SerializeObject(tutorial);
        File.WriteAllText(jsonPath, json);
        
        using (FileStream zipToOpen = new FileStream(zipPath, FileMode.Create))
        {
            using (ZipArchive archive = new ZipArchive(zipToOpen, ZipArchiveMode.Create))
            {
                archive.CreateEntryFromFile(jsonPath, Path.GetFileName(jsonPath));
            }
        }

        File.Delete(jsonPath);

        return tutorial;
    }

    /*public List<IHTutorial> GetAllLocalSavedTutorials()
    {
        string savesPath = Path.Combine(applicationPath, "saves");

        List<IHTutorial> tutorials = new List<IHTutorial>();

        if (!Directory.Exists(savesPath))
            return tutorials;

        foreach (string zipFilePath in Directory.GetFiles(savesPath, "*.zip"))
        {
            try
            {
                using (FileStream zipStream = new FileStream(zipFilePath, FileMode.Open))
                using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
                {
                    ZipArchiveEntry jsonEntry = archive.Entries
                        .FirstOrDefault(e => e.FullName.EndsWith(".json", StringComparison.OrdinalIgnoreCase));

                    if (jsonEntry == null)
                        continue;

                    using (StreamReader reader = new StreamReader(jsonEntry.Open()))
                    {
                        string json = reader.ReadToEnd();

                        IHTutorial tutorial = JsonConvert.DeserializeObject<IHTutorial>(json);

                        if (tutorial != null)
                            tutorials.Add(tutorial);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Nem sikerült beolvasni a ZIP-et: {zipFilePath}\n{ex}");
            }
        }

        return tutorials;
    }*/
}

public static class UnityWebRequestExtension
{
    public static TaskAwaiter GetAwaiter(this UnityWebRequestAsyncOperation asyncOp)
    {
        var tcs = new TaskCompletionSource<object>();

        asyncOp.completed += _ => tcs.SetResult(null);

        return ((Task)tcs.Task).GetAwaiter();
    }
}