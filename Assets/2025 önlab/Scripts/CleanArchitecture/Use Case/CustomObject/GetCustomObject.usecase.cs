using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class GetCustomObjectUsecase
{
    private readonly ICustomObjectService _customObjectService;
    private readonly ICustomObjectListService _customObjectListService;

    public GetCustomObjectUsecase(ICustomObjectService customObjectService, ICustomObjectListService customObjectListService)
    {
        _customObjectService = customObjectService;
        _customObjectListService = customObjectListService;
    }

    public CustomObjectListItemDto GetCustomObject()
    {
        return _customObjectService.GetCustomObject();
    }

    public Sprite GetCustomObjectPreviewImage()
    {
        return _customObjectService.GetPreviewImage();
    }

    public Task<List<CustomObjectListItemDto>> ListCustomObjects()
    {
        return _customObjectListService.ListCustomObjects();
    }

    public Task<List<CustomObjectListItemDto>> ListAddedCustomObjectsForUser()
    {
        return _customObjectListService.ListAddedCustomObjectsForUser();
    }

    public Task<List<CustomObjectListItemDto>> ListCustomObjectsForUser()
    {
        return _customObjectListService.ListCustomObjectsForUser();
    }

    public Task<List<CustomObjectListItemDto>> ListCustomObjectsForEditor()
    {
        return _customObjectListService.ListCustomObjectsForEditor();
    }
}