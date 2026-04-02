using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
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
    private static string apiUrl = "http://localhost:3000/app/tutorial";

    public async static Task<bool> SaveTutorial(UpdateTutorialRequest request)
    {
        byte[] zipBytes = ZipBuilder.BuildZip(request);

        List<IMultipartFormSection> form = new List<IMultipartFormSection>
        {
            new MultipartFormFileSection(
                "file",
                zipBytes,
                "tutorial_update.zip",
                "application/zip"
            )
        };

        using UnityWebRequest req = UnityWebRequest.Post(apiUrl + "/update", form);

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

    ///BUILT APK
    String applicationPath = Application.persistentDataPath;
    ///BUILT APK
    //String applicationPath = Application.dataPath;
        

    /// <summary>
    /// Backend API
    /// </summary>
    public List<IHTutorialList> LoadTutorialTitlesFromJson()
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

    /// <summary>
    /// Backend API
    /// </summary>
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
    }

    public List<IHTutorialList> LoadTutorials()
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
    }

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

    public void SaveTutorial(IHTutorial tutorial)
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
    }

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
            tutorial.id = GenerateObjectId();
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

    public List<IHTutorial> GetAllLocalSavedTutorials()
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
    }

    private string GenerateObjectId()
    {
        byte[] bytes = new byte[12];
        System.Security.Cryptography.RandomNumberGenerator.Fill(bytes);
        return BitConverter.ToString(bytes).Replace("-", "").ToLower();
    }
}
