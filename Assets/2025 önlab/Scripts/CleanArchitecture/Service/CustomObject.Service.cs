using System;
using System.Threading.Tasks;
using UnityEngine;

public class CustomObjectService : ICustomObjectService
{
    private readonly IHttpClientService _httpService;
    private CustomObjectListItemDto customObject;
    private Sprite previewImage;
    private CustomObjectScaleEditMode scaleEditMode = CustomObjectScaleEditMode.None;
    private int scaleEditPresetIndex = -1;
    private bool proportionalScale;

    public CustomObjectService(IHttpClientService httpService)
    {
        _httpService = httpService;
    }

    public void SetCustomObject(CustomObjectListItemDto customObject)
    {
        if (this.customObject?._id != customObject?._id)
        {
            ExitScaleEdit();
        }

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
            customObject.scalePresets = new ();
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

    public CustomObjectScaleEditMode GetScaleEditMode()
    {
        return scaleEditMode;
    }

    public int GetScaleEditPresetIndex()
    {
        return scaleEditPresetIndex;
    }

    public bool GetProportionalScale()
    {
        return proportionalScale;
    }

    public void StartScaleEdit(CustomObjectScaleEditMode mode, int presetIndex = -1)
    {
        if (customObject == null)
            throw new InvalidOperationException("No custom object selected.");

        if (mode == CustomObjectScaleEditMode.Default && !customObject.hasEditAccess)
            throw new InvalidOperationException("Only users with edit access can edit the default scale.");

        if (mode == CustomObjectScaleEditMode.Preset)
        {
            if (!customObject.isOwned && !customObject.isAdded)
                throw new InvalidOperationException("Custom object is not in the library.");

            if (customObject.scalePresets == null || presetIndex < 0 || presetIndex >= customObject.scalePresets.Count)
                throw new ArgumentOutOfRangeException(nameof(presetIndex));
        }

        scaleEditMode = mode;
        scaleEditPresetIndex = mode == CustomObjectScaleEditMode.Preset ? presetIndex : -1;
        proportionalScale = false;
    }

    public Vector3Data GetScaleBeingEdited()
    {
        if (customObject == null)
            return null;

        if (scaleEditMode == CustomObjectScaleEditMode.Default)
            return customObject.scale;

        if (scaleEditMode == CustomObjectScaleEditMode.Preset)
        {
            if (customObject.scalePresets == null || scaleEditPresetIndex < 0 || scaleEditPresetIndex >= customObject.scalePresets.Count)
                return null;

            return customObject.scalePresets[scaleEditPresetIndex];
        }

        return null;
    }

    public bool ToggleProportionalScale()
    {
        proportionalScale = !proportionalScale;
        return proportionalScale;
    }

    public void ExitScaleEdit()
    {
        scaleEditMode = CustomObjectScaleEditMode.None;
        scaleEditPresetIndex = -1;
        proportionalScale = false;
    }
}