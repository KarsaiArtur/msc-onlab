using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public class ApiService : IApiService
{
    private static string ApiUrl => $"http://{Variables.BackendUrl}:{Variables.BackendPort}/app";
    private readonly IAuthTokenProvider _tokenProvider;

    public ApiService(IAuthTokenProvider tokenProvider)
    {
        _tokenProvider = tokenProvider; 
    }

    private void SetAuthorizationHeader(UnityWebRequest req)
    {
        string token = _tokenProvider.GetToken();

        if (!string.IsNullOrEmpty(token))
            req.SetRequestHeader("Authorization", $"Bearer {token}");
    }

    public async Task<T> Get<T>(string endpoint)
    {
        using var req = UnityWebRequest.Get(ApiUrl + endpoint);

        SetAuthorizationHeader(req);

        await req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
            throw new Exception($"Error while fetching data: " + ApiUrl + endpoint + " " + req.error);

        return JsonConvert.DeserializeObject<T>(req.downloadHandler.text);
    }

    public async Task<T> Post<T>(string endpoint, object body)
    {
        using var req = new UnityWebRequest(ApiUrl + endpoint, "POST");

        var json = body == null ? "{}" : JsonConvert.SerializeObject(body);
        req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        SetAuthorizationHeader(req);

        await req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
            throw new Exception(req.error);

            var response = req.downloadHandler.text;

        if (typeof(T) == typeof(string))
        {
            try
            {
                return JsonConvert.DeserializeObject<T>(response);
            }
            catch (JsonReaderException)
            {
                return (T)(object)response;
            }
        }

        return JsonConvert.DeserializeObject<T>(response);
    }

    public async Task Delete(string endpoint)
    {
        using var req = UnityWebRequest.Delete(ApiUrl + endpoint);

        SetAuthorizationHeader(req);

        await req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
            throw new Exception(req.error);
    }

    public async Task<byte[]> GetBytes(string endpoint)
    {
        using var req = UnityWebRequest.Get(ApiUrl + endpoint);

        SetAuthorizationHeader(req);

        await req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
            throw new Exception(req.error);

        return req.downloadHandler.data;
    }

    public async Task<byte[]> PostBytes(string endpoint, object body)
    {
        using var req = new UnityWebRequest(ApiUrl + endpoint, "POST");

        var json = body == null ? "{}" : JsonConvert.SerializeObject(body);
        req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        SetAuthorizationHeader(req);

        await req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
            throw new Exception(req.error);

        return req.downloadHandler.data;
    }

    public async Task<T> PostMultipart<T>(string endpoint, List<IMultipartFormSection> form)
    {
        using var req = UnityWebRequest.Post(ApiUrl + endpoint, form);

        SetAuthorizationHeader(req);

        await req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
            throw new Exception(req.error);

        return JsonConvert.DeserializeObject<T>(req.downloadHandler.text);
    }

    public async Task<Texture2D> GetTexture(string endpoint)
    {
        using var req = UnityWebRequestTexture.GetTexture(
            ApiUrl + endpoint,
            nonReadable: false
        );

        SetAuthorizationHeader(req);

        await req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
            throw new Exception(req.error);

        return DownloadHandlerTexture.GetContent(req);
    }
}