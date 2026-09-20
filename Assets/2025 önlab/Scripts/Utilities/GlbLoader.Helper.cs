

using System.Threading.Tasks;
using GLTFast;
using UnityEngine;

public class GlbLoaderHelper
{

    async static public Task<GameObject> LoadCustomObject(byte[] glbData)
    {
        GltfImport gltf = new();
        await gltf.Load(glbData);

        GameObject customObject = new GameObject("Model");
        await gltf.InstantiateMainSceneAsync(customObject.transform);
        customObject.transform.position = Vector3.zero;

        return customObject;
    }
}