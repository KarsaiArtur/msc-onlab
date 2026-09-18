using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICustomObjectService
{
    Task EditCustomObjectScale(string customObjectId, Scale scale);
    Task<List<IHCustomObject>> ListCustomObjects();
    Task<byte[]> LoadGlb(string customObjectId);
}