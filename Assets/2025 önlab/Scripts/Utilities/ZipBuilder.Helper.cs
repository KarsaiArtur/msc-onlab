using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using Newtonsoft.Json;

public static class ZipBuilderHelper
{

    public class BuildZipRequest
    {
        public object tutorial;
        public object tutorialObjects;
        public object tutorialTasks;
        public object targetAreas;
        public byte[] previewImage;
        public object deletedLists;
    }
    
    public static byte[] BuildZip(BuildZipRequest request)
    {
        using MemoryStream ms = new MemoryStream();

        using (ZipArchive archive = new ZipArchive(ms, ZipArchiveMode.Create, true))
        {
            AddJsonEntry(archive, "tutorial.json", request.tutorial);
            AddJsonEntry(archive, "tutorialObjects.json", request.tutorialObjects);
            AddJsonEntry(archive, "targetAreas.json", request.targetAreas);
            AddJsonEntry(archive, "tutorialTasks.json", request.tutorialTasks);
            AddJsonEntry(archive, "deletedLists.json", request.deletedLists);
            AddPngEntry(archive, "preview.png", request.previewImage);
        }

        return ms.ToArray();
    }

    private static void AddPngEntry(ZipArchive archive, string fileName, byte[] data)
    {
        if (data != null && data.Length > 0)
        {
            ZipArchiveEntry entry = archive.CreateEntry(fileName, CompressionLevel.NoCompression);

            using Stream stream = entry.Open();
            stream.Write(data, 0, data.Length);
        }
    }

    private static void AddJsonEntry(ZipArchive archive, string fileName, object data)
    {
        string json = JsonConvert.SerializeObject(data, Formatting.Indented);

        ZipArchiveEntry entry = archive.CreateEntry(fileName, CompressionLevel.Optimal);

        using Stream entryStream = entry.Open();
        using StreamWriter writer = new StreamWriter(entryStream, Encoding.UTF8);
        writer.Write(json);
    }

    public static BuildZipRequest ParseZip(byte[] zipBytes)
    {
        BuildZipRequest request = new BuildZipRequest();

        using MemoryStream ms = new MemoryStream(zipBytes);
        using ZipArchive archive = new ZipArchive(ms, ZipArchiveMode.Read);

        foreach (var entry in archive.Entries)
        {
            if (entry.Name == "preview.png")
            {
                using Stream imageStream = entry.Open();
                using MemoryStream imageMemory = new MemoryStream();

                imageStream.CopyTo(imageMemory);
                request.previewImage = imageMemory.ToArray();

                continue;
            }
            
            using Stream entryStream = entry.Open();
            using StreamReader reader = new StreamReader(entryStream, Encoding.UTF8);

            string json = reader.ReadToEnd();

            switch (entry.Name)
            {
                case "tutorial.json":
                    request.tutorial = JsonConvert.DeserializeObject<TutorialData>(json);
                    break;

                case "tutorialObjects.json":
                    request.tutorialObjects = JsonConvert.DeserializeObject<List<TutorialObjectData>>(json);
                    break;

                case "targetAreas.json":
                    request.targetAreas = JsonConvert.DeserializeObject<List<TargetAreaData>>(json);
                    break;

                case "tutorialTasks.json":
                    request.tutorialTasks = JsonConvert.DeserializeObject<List<TutorialTaskData>>(json);
                    break;
                    
                case "deletedLists.json":
                    request.deletedLists = JsonConvert.DeserializeObject<DeletedListsData>(json);
                    break;
            }
        }

        return request;
    }
}