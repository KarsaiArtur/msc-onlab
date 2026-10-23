using System.Threading.Tasks;
using UnityEngine;

public class CustomObjectService : ICustomObjectService
{
    private readonly IHttpClientService _httpService;
    private CustomObjectListItemDto customObject;
    private Sprite previewImage;

    public CustomObjectService(IHttpClientService httpService)
    {
        _httpService = httpService;
    }

    public void SetCustomObject(CustomObjectListItemDto customObject)
    {
        this.customObject = customObject;
        ClearPreviewImage();
    }

    public CustomObjectListItemDto GetCustomObject()
    {
        return customObject;
    }

    public void SetPreviewImage(Sprite previewImage)
    {
        this.previewImage = previewImage;
    }

    public Sprite GetPreviewImage()
    {
        return previewImage;
    }

    public void ClearPreviewImage()
    {
        previewImage = null;
    }

    public async Task<CustomObjectListItemDto> EditCustomObjectScale(string customObjectId, Vector3Data scale)
    {
        var updatedCustomObject = await _httpService.EditScale(customObjectId, scale);

        if (customObject != null && customObject._id == customObjectId)
        {
            customObject = updatedCustomObject;
        }

        return updatedCustomObject;
    }

    public async Task<Sprite> LoadCustomObjectPreview(string customObjectId, bool setPreviewImage = false)
    {
        var loadedPreviewImage = await _httpService.LoadCustomObjectPreview(customObjectId);

        if (setPreviewImage && customObject != null && customObject._id == customObjectId)
        {
            SetPreviewImage(loadedPreviewImage);
        }

        return loadedPreviewImage;
    }

    public Task<byte[]> LoadCustomObjectGlb(string customObjectId)
    {
        return _httpService.LoadCustomObjectGlb(customObjectId);
    }

    public async Task<CustomObjectListItemDto> GetCustomObjectById(string customObjectId)
    {
        return await _httpService.GetCustomObjectById(customObjectId);
    }

    public async Task<bool> ToggleCustomObjectPublished(string customObjectId)
    {
        var isPublic = await _httpService.ToggleCustomObjectPublished(customObjectId);

        if (customObject != null && customObject._id == customObjectId)
        {
            customObject.isPublic = isPublic;
        }

        return isPublic;
    }

    public async Task AddCustomObjectToLibrary(string customObjectId)
    {
        await _httpService.AddCustomObjectToLibrary(customObjectId);

        if (customObject != null && customObject._id == customObjectId)
        {
            customObject.isAdded = true;
        }
    }

    public async Task UnaddCustomObjectFromLibrary(string customObjectId)
    {
        await _httpService.UnaddCustomObjectFromLibrary(customObjectId);

        if (customObject != null && customObject._id == customObjectId)
        {
            customObject.isAdded = false;
        }
    }

    public async Task<UserCustomObjectLibraryDto> UpdateCustomObjectScalePresets(string customObjectId, UpdateCustomObjectScalePresetsRequestDto request)
    {
        var libraryEntry = await _httpService.UpdateCustomObjectScalePresets(customObjectId, request);

        if (customObject != null && customObject._id == customObjectId)
        {
            customObject.scalePresets = libraryEntry.scalePresets;
        }

        return libraryEntry;
    }
}