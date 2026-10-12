using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public interface IApiService
{
    Task<T> Get<T>(string endpoint);
    Task<T> Post<T>(string endpoint, object body);
    Task Delete(string endpoint);
    Task<byte[]> GetBytes(string endpoint);
    Task<byte[]> PostBytes(string endpoint, object body);
    Task<T> PostMultipart<T>(string endpoint, List<IMultipartFormSection> form);
    Task<Texture2D> GetTexture(string endpoint);
}