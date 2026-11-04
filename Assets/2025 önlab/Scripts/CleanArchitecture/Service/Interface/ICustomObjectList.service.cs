using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICustomObjectListService
{
    Task<List<CustomObjectListItemDto>> ListCustomObjects();
    Task<List<CustomObjectListItemDto>> ListCustomObjectsForUser();
    Task<List<CustomObjectListItemDto>> ListAddedCustomObjectsForUser();
    Task<List<CustomObjectListItemDto>> ListCustomObjectsForEditor();
}