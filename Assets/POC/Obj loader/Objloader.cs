using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Dummiesman;
using GLTFast;
using UnityEngine;
using UnityEngine.Networking;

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
            await DownloadAndLoadGlb();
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
    
    async Task DownloadAndLoadGlb()
    {
        byte[] glbData = await Download(apiUrl + "/get-obj/69ae10ea69467ec647d9c2f8");

        var gltf = new GltfImport();

        await gltf.Load(glbData);

        GameObject go = new GameObject("Model");

        await gltf.InstantiateMainSceneAsync(go.transform);

        go.transform.position = Vector3.zero;
    }

    async Task<byte[]> Download(string url)
    {
        using UnityWebRequest req = UnityWebRequest.Get(url);
        await req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(req.error);
            return null;
        }

        return req.downloadHandler.data;
    }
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