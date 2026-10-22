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

    public string SaveZipLocally(byte[] zipBytes, string tutorialId, string userId)
    {
        if (zipBytes == null || zipBytes.Length == 0)
        {
            Debug.LogWarning("ZIP is empty");
            return null;
        }

        string savesPath = Path.Combine(ApplicationPath, $"saves/{userId}");

        if (!Directory.Exists(savesPath))
            Directory.CreateDirectory(savesPath);

        string fullPath = Path.Combine(savesPath, $"{tutorialId}.zip");

        File.WriteAllBytes(fullPath, zipBytes);

        Debug.Log($"ZIP saved to: {fullPath}");

        return fullPath;
    }

    public List<TutorialData> GetAllLocalSavedTutorials(string userId)
    {
        string savesPath = Path.Combine(ApplicationPath, $"saves/{userId}");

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
                Debug.LogWarning($"Nem sikerült beolvasni a ZIP-et: {zipFilePath}\n{ex}");
            }
        }

        return tutorials;
    }
    public bool IsTutorialInstalled(string tutorialId, string userId)
    {
        return File.Exists(Path.Combine(ApplicationPath, $"saves/{userId}", $"{tutorialId}.zip"));
    }

    public LocalTutorialBundleDto LoadLocalTutorialZip(string tutorialId, string userId)
    {
        string savesPath = Path.Combine(ApplicationPath, $"saves/{userId}");
        string zipPath = Path.Combine(savesPath, $"{tutorialId}.zip");

        if (!File.Exists(zipPath))
        {
            Debug.LogWarning($"ZIP nem található: {zipPath}");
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
                targetAreas = parsed.targetAreas as List<TargetAreaData> ?? new(),
                deletedLists = parsed.deletedLists as DeletedListsData ?? new(),
            };
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Hiba a ZIP beolvasásakor: {zipPath}\n{ex}");
            return null;
        }
    }

    public void RemoveTutorialFromLocal(string tutorialId, string userId)
    {
        if (string.IsNullOrWhiteSpace(tutorialId))
        {
            Debug.LogWarning("RemoveTutorialFromLocal: Az ID érvénytelen!");
            return;
        }

        string zipPath = Path.Combine(ApplicationPath, $"saves/{userId}", $"{tutorialId}.zip");

        if (File.Exists(zipPath))
            File.Delete(zipPath);
        else
            Debug.LogWarning($"Nem található törlendő ZIP: {zipPath}");
    }

    public TutorialData GetLocalTutorialData(string tutorialId, string userId)
    {
        string savesPath = Path.Combine(ApplicationPath, $"saves/{userId}");
        string zipFilePath = Path.Combine(savesPath, $"{tutorialId}.zip");

        TutorialData tutorial = null;

        if (!Directory.Exists(savesPath))
            return tutorial;

        try
        {
            using FileStream zipStream = new(zipFilePath, FileMode.Open);
            using ZipArchive archive = new(zipStream, ZipArchiveMode.Read);

            ZipArchiveEntry jsonEntry = archive.Entries
                .FirstOrDefault(e =>
                    Path.GetFileName(e.FullName)
                        .Equals("tutorial.json", StringComparison.OrdinalIgnoreCase));

            if (jsonEntry != null)
            {
                using StreamReader reader = new(jsonEntry.Open());

                string json = reader.ReadToEnd();
                tutorial = JsonConvert.DeserializeObject<TutorialData>(json);
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Nem sikerült beolvasni a ZIP-et: {zipFilePath}\n{ex}");
            return null;
        }

        return tutorial;
    }

    public byte[] GetLocalTutorialPreviewImage(string tutorialId, string userId)
    {
        string zipPath = Path.Combine(ApplicationPath, "saves", userId, $"{tutorialId}.zip");

        if (!File.Exists(zipPath))
            return null;

        using FileStream zipStream = new(
            zipPath,
            FileMode.Open,
            FileAccess.Read
        );

        using ZipArchive archive = new(
            zipStream,
            ZipArchiveMode.Read
        );

        var entry = archive.GetEntry("preview.png");

        if (entry == null)
            return null;

        using Stream stream = entry.Open();
        using MemoryStream memory = new();

        stream.CopyTo(memory);

        return memory.ToArray();
    }
}