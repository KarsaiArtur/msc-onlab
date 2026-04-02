using System.IO;
using System.IO.Compression;
using System.Text;
using Newtonsoft.Json;

public static class ZipBuilder
{
    public static byte[] BuildZip(UpdateTutorialRequest request)
    {
        using MemoryStream ms = new MemoryStream();

        using (ZipArchive archive = new ZipArchive(ms, ZipArchiveMode.Create, true))
        {
            AddJsonEntry(archive, "tutorial.json", request.tutorial);
            AddJsonEntry(archive, "tutorialObjects.json", request.tutorialObjects);
            AddJsonEntry(archive, "targetAreas.json", request.targetAreas);
            AddJsonEntry(archive, "tutorialTasks.json", request.tutorialTasks);
        }

        return ms.ToArray();
    }

    private static void AddJsonEntry(ZipArchive archive, string fileName, object data)
    {
        string json = JsonConvert.SerializeObject(data, Formatting.Indented);

        ZipArchiveEntry entry = archive.CreateEntry(fileName, CompressionLevel.Optimal);

        using Stream entryStream = entry.Open();
        using StreamWriter writer = new StreamWriter(entryStream, Encoding.UTF8);
        writer.Write(json);
    }
}