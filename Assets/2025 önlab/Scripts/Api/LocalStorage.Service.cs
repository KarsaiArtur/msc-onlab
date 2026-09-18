using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

public class LocalStorageService : ILocalStorageService
{
    private static readonly string ApplicationPath = Application.persistentDataPath;

    public string SaveZipLocally(byte[] zipBytes, string tutorialId)
    {
        if (zipBytes == null || zipBytes.Length == 0)
        {
            Debug.LogError("ZIP is empty");
            return null;
        }

        string savesPath = Path.Combine(ApplicationPath, "saves");

        if (!Directory.Exists(savesPath))
            Directory.CreateDirectory(savesPath);

        string fullPath = Path.Combine(savesPath, $"{tutorialId}.zip");

        File.WriteAllBytes(fullPath, zipBytes);

        Debug.Log($"ZIP saved to: {fullPath}");

        return fullPath;
    }

    public List<TutorialData> GetAllLocalSavedTutorials()
    {
        string savesPath = Path.Combine(ApplicationPath, "saves");

        List<TutorialData> tutorials = new();

        if (!Directory.Exists(savesPath))
            return tutorials;

        foreach (string zipFilePath in Directory.GetFiles(savesPath, "*.zip"))
        {
            try
            {
                using FileStream zipStream = new(zipFilePath, FileMode.Open);
                using ZipArchive archive = new(zipStream, ZipArchiveMode.Read);

                ZipArchiveEntry jsonEntry = archive.Entries
                    .FirstOrDefault(e =>
                        Path.GetFileName(e.FullName)
                            .Equals("tutorial.json", StringComparison.OrdinalIgnoreCase));

                if (jsonEntry == null)
                    continue;

                using StreamReader reader = new(jsonEntry.Open());

                string json = reader.ReadToEnd();
                TutorialData tutorial = JsonConvert.DeserializeObject<TutorialData>(json);

                if (tutorial != null)
                    tutorials.Add(tutorial);
            }
            catch (Exception ex)
            {
                Debug.LogError($"Nem sikerült beolvasni a ZIP-et: {zipFilePath}\n{ex}");
            }
        }

        return tutorials;
    }

    public LocalTutorialBundleDto LoadLocalTutorialZip(string tutorialId)
    {
        string savesPath = Path.Combine(ApplicationPath, "saves");
        string zipPath = Path.Combine(savesPath, $"{tutorialId}.zip");

        if (!File.Exists(zipPath))
        {
            Debug.LogError($"ZIP nem található: {zipPath}");
            return null;
        }

        try
        {
            byte[] zipBytes = File.ReadAllBytes(zipPath);

            var parsed = ZipBuilderHelper.ParseZip(zipBytes);

            return new LocalTutorialBundleDto
            {
                tutorial = parsed.tutorial as TutorialData,
                tutorialObjects = parsed.tutorialObjects as List<TutorialObjectData> ?? new(),
                tutorialTasks = parsed.tutorialTasks as List<TutorialTaskData> ?? new(),
                targetAreas = parsed.targetAreas as List<TargetAreaData> ?? new()
            };
        }
        catch (Exception ex)
        {
            Debug.LogError($"Hiba a ZIP beolvasásakor: {zipPath}\n{ex}");
            return null;
        }
    }

    public IHTutorial LoadTutorialFromJsonById(string id)
    {
        string path = Path.Combine(ApplicationPath, "JSON", $"{id}.json");

        if (!File.Exists(path))
            throw new FileNotFoundException("A json fájl nem található!", path);

        using StreamReader reader = new(path);

        string json = reader.ReadToEnd();
        return JsonConvert.DeserializeObject<IHTutorial>(json);
    }

    public void SaveTutorialJson(IHTutorial tutorial)
    {
        string dir = Path.Combine(ApplicationPath, "JSON");

        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        string path = Path.Combine(dir, $"{tutorial.id}.json");

        string json = JsonConvert.SerializeObject(tutorial, Formatting.Indented);
        File.WriteAllText(path, json);
    }

    public void RemoveTutorialFromLocal(string tutorialId)
    {
        if (string.IsNullOrWhiteSpace(tutorialId))
        {
            Debug.LogError("RemoveTutorialFromLocal: Az ID érvénytelen!");
            return;
        }

        string zipPath = Path.Combine(ApplicationPath, "saves", $"{tutorialId}.zip");

        if (File.Exists(zipPath))
            File.Delete(zipPath);
        else
            Debug.LogWarning($"Nem található törlendő ZIP: {zipPath}");
    }

    public IHTutorial SaveTutorialLocal(IHTutorial tutorial)
    {
        string savesPath = Path.Combine(ApplicationPath, "saves");

        if (!Directory.Exists(savesPath))
            Directory.CreateDirectory(savesPath);

        string jsonPath = Path.Combine(savesPath, $"{tutorial.id}.json");
        string zipPath = Path.Combine(savesPath, $"{tutorial.id}.zip");

        if (File.Exists(zipPath))
            File.Delete(zipPath);

        File.WriteAllText(jsonPath, JsonConvert.SerializeObject(tutorial));

        using (FileStream zipToOpen = new(zipPath, FileMode.Create))
        using (ZipArchive archive = new(zipToOpen, ZipArchiveMode.Create))
        {
            archive.CreateEntryFromFile(jsonPath, Path.GetFileName(jsonPath));
        }

        File.Delete(jsonPath);

        return tutorial;
    }
}