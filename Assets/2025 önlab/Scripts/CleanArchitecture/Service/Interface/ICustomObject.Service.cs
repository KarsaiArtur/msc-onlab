using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public interface ICustomObjectService
{
    Task EditCustomObjectScale(string customObjectId, Vector3Data scale);
    Task<List<IHCustomObject>> ListCustomObjects();
    Task<Sprite> LoadCustomObjectPreview(string customObjectId);
    Task<IHCustomObject> GetCustomObjectData(string customObjectId);
    Task<byte[]> LoadGlb(string customObjectId);
}