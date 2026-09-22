using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICustomObjectService
{
    Task EditCustomObjectScale(string customObjectId, Vector3Data scale);
    Task<List<IHCustomObject>> ListCustomObjects();
    Task<IHCustomObject> GetCustomObjectData(string customObjectId);
    Task<byte[]> LoadGlb(string customObjectId);
}