

using System.Threading.Tasks;
using GLTFast;
using UnityEngine;

public class GlbLoaderHelper
{
    static GltfImport gltf = new();

    async static public Task<GameObject> LoadCustomObject(byte[] glbData)
    {
        await gltf.Load(glbData);

        GameObject customObject = new GameObject("Model");
        await gltf.InstantiateMainSceneAsync(customObject.transform);
        customObject.transform.position = Vector3.zero;

        return customObject;
    }
}