using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Dummiesman;
using GLTFast;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class Objloader : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private string apiUrl = "http://localhost:3000/app/model";

    public async void ListGlbs()
    {
        try
        {
            await DownloadAndLoadZip();
        }
        catch (System.Exception e)
        {
            Debug.LogError(e);
        }
    }

    async Task DownloadAndLoadZip()
    {
        byte[] zipData = await Download(apiUrl + "/list/custom-objects", "POST");

        if (zipData == null)
            return;

        Dictionary<string, Texture2D> previews = new Dictionary<string, Texture2D>();
        CustomObjectMeta[] metadata = null;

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

                    metadata = JsonHelper.FromJson<CustomObjectMeta>(json);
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

        Debug.Log("Objects found: " + metadata.Length);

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

                var previewGO = Instantiate(customObjectPrefab, customObjectsPanel.transform);
                var previewImage = previewGO.GetComponentsInChildren<Image>();
                previewImage[1].sprite = sprite;
                previewGO.GetComponentInChildren<TextMeshProUGUI>().text = obj.name;
                previewGO.transform.SetParent(customObjectsPanel.transform, false);
                previewGO.GetComponentInChildren<Button>().onClick.AddListener(async () => await DownloadAndLoadGlb(obj.id));
            }
        }
    }

    [SerializeField] private GameObject customObjectsPanel;
    [SerializeField] private GameObject customObjectPrefab;

    [System.Serializable]
    public class CustomObjectMeta
    {
        public string id;
        public string name;
        public string glbId;
    }

    public static class JsonHelper
    {
        public static T[] FromJson<T>(string json)
        {
            string newJson = "{ \"array\": " + json + "}";
            Wrapper<T> wrapper = JsonUtility.FromJson<Wrapper<T>>(newJson);
            return wrapper.array;
        }

        [System.Serializable]
        private class Wrapper<T>
        {
            public T[] array;
        }
    }

    /*async Task DownloadAndLoadZip()
    {
        byte[] zipData = await Download(apiUrl + "/list-glb", "POST");

        if (zipData == null)
            return;

        int glbCount = 0;

        using (MemoryStream ms = new MemoryStream(zipData))
        using (ZipArchive archive = new ZipArchive(ms))
        {
            foreach (ZipArchiveEntry entry in archive.Entries)
            {
                if (entry.FullName.EndsWith(".glb"))
                {
                    glbCount++;

                    using var entryStream = entry.Open();
                    using var mem = new MemoryStream();
                    entryStream.CopyTo(mem);

                    byte[] glbData = mem.ToArray();

                    await LoadGlb(glbData);
                }
            }
        }

        Debug.Log("GLB files in zip: " + glbCount);
    }*/
    
    async Task LoadGlb(byte[] glbData)
    {
        var gltf = new GltfImport();

        await gltf.Load(glbData);

        GameObject go = new GameObject("Model");

        await gltf.InstantiateMainSceneAsync(go.transform);

        go.transform.position = Vector3.zero;
    }

    public async void UploadMonkey()
    {
        try
        {
            /*string path = Path.Combine(Application.dataPath, "POC/Obj loader/objs/Lamborghini_Aventador.obj");
            string objId = await UploadObjAsync(path);
            path = Path.Combine(Application.dataPath, "POC/Obj loader/objs/Lamborghini_Aventador.mtl");
            await UploadMtlAsync(path, objId);
            path = Path.Combine(Application.dataPath, "POC/Obj loader/objs/Lamborginhi Aventador_diffuse.jpeg");
            await UploadTextureAsync(path, objId);*/
            string path = Path.Combine(Application.dataPath, "POC/Obj loader/objs/CARModel.glb");
            string objId = await UploadGlbAsync(path);
        }
        catch (System.Exception e)
        {
            Debug.LogError(e);
        }
    }

    

    public async Task<string> UploadGlbAsync(string filePath)
    {
        byte[] fileData = File.ReadAllBytes(filePath);

        WWWForm form = new WWWForm();
        form.AddBinaryData(
            "file",
            fileData,
            Path.GetFileName(filePath),
            "application/octet-stream"
        );

        using UnityWebRequest request = UnityWebRequest.Post(apiUrl + "/upload-glb", form);

        await request.SendWebRequest();
        
        string responseText = request.downloadHandler.text.Replace("\"", "");;

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Upload failed " + apiUrl + "/upload-glb: " + request.error);
        }
        else
        {
            Debug.Log("Upload success: " + request.downloadHandler.text);
        }
        
        return responseText;
    }

    public async Task<string> UploadObjAsync(string filePath)
    {
        byte[] fileData = File.ReadAllBytes(filePath);

        WWWForm form = new WWWForm();
        form.AddBinaryData(
            "file",
            fileData,
            Path.GetFileName(filePath),
            "application/octet-stream"
        );

        using UnityWebRequest request = UnityWebRequest.Post(apiUrl + "/upload-obj", form);

        await request.SendWebRequest();
        
        string responseText = request.downloadHandler.text.Replace("\"", "");;

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Upload failed " + apiUrl + "/upload-obj: " + request.error);
        }
        else
        {
            Debug.Log("Upload success: " + request.downloadHandler.text);
        }
        
        return responseText;
    }

    public async Task UploadMtlAsync(string filePath, string objId)
    {
        byte[] fileData = File.ReadAllBytes(filePath);

        WWWForm form = new WWWForm();
        form.AddField("objId", objId);
        form.AddBinaryData(
            "file",
            fileData,
            Path.GetFileName(filePath),
            "application/octet-stream"
        );

        using UnityWebRequest request = UnityWebRequest.Post(apiUrl + "/upload-mtl", form);

        await request.SendWebRequest();
        

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Upload failed " + apiUrl + "/upload-mtl: " + request.error);
        }
        else
        {
            Debug.Log("Upload success: " + request.downloadHandler.text);
        }
    }

    public async Task UploadTextureAsync(string filePath, string objId)
    {
        byte[] fileData = File.ReadAllBytes(filePath);

        WWWForm form = new WWWForm();
        form.AddField("objId", objId);
        form.AddBinaryData(
            "file",
            fileData,
            Path.GetFileName(filePath),
            "application/octet-stream"
        );

        using UnityWebRequest request = UnityWebRequest.Post(apiUrl + "/upload-texture", form);

        await request.SendWebRequest();
        

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Upload failed " + apiUrl + "/upload-texture: " + request.error);
        }
        else
        {
            Debug.Log("Upload success: " + request.downloadHandler.text);
        }
    }

    public async void DownloadMonkey()
    {
        try
        {
            //await DownloadAndLoadObj();
            await DownloadAndLoadGlb("todo");
        }
        catch (System.Exception e)
        {
            Debug.LogError(e);
        }
    }

    /*async Task DownloadAndLoadObj()
    {
        byte[] objData = await Download(apiUrl + "/get-obj/69adffa669467ec647d9c2d6");
        byte[] mtlData = await Download(apiUrl + "/get-mtl/69adffa669467ec647d9c2d6");
        byte[] texData = await Download(apiUrl + "/get-texture/69adffa669467ec647d9c2d6");

        MemoryStream objStream = new MemoryStream(objData);
        MemoryStream mtlStream = new MemoryStream(mtlData);

        Texture2D tex = new Texture2D(2,2);
        tex.LoadImage(texData);

        OBJLoader loader = new OBJLoader();

        GameObject obj = loader.Load(objStream, mtlStream);

        // apply texture manually
        foreach (var r in obj.GetComponentsInChildren<Renderer>())
        {
            Material mat = new Material(
                Shader.Find("Universal Render Pipeline/Lit")
            );

            mat.mainTexture = tex;

            r.material = mat;
        }

        obj.transform.position = Vector3.zero;
    }*/
    
    async Task DownloadAndLoadGlb(string customObjectId)
    {
        byte[] glbData = await Download(apiUrl + "/get-glb/" + customObjectId, "GET");

        var gltf = new GltfImport();

        await gltf.Load(glbData);

        GameObject go = new GameObject("Model");

        await gltf.InstantiateMainSceneAsync(go.transform);

        go.transform.position = Vector3.zero;
    }

    async Task<byte[]> Download(string url, string method)
    {
        UnityWebRequest req = null;
        if (method == "POST")
        {
            string json = "{\"page\":1}";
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
}