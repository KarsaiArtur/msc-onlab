using System.Threading.Tasks;
using UnityEngine;

public interface ICustomObjectService
{
    void SetCustomObject(CustomObjectListItemDto customObject);
    CustomObjectListItemDto GetCustomObject();

    void SetPreviewImage(Sprite previewImage);
    Sprite GetPreviewImage();
    void ClearPreviewImage();

    Task<CustomObjectListItemDto> EditCustomObjectScale(string customObjectId, Vector3Data scale);
    Task<Sprite> LoadCustomObjectPreview(string customObjectId, bool setPreviewImage = false);
    Task<byte[]> LoadCustomObjectGlb(string customObjectId);

    Task<CustomObjectListItemDto> GetCustomObjectById(string customObjectId);
    Task<bool> ToggleCustomObjectPublished(string customObjectId);

    Task AddCustomObjectToLibrary(string customObjectId);
    Task UnaddCustomObjectFromLibrary(string customObjectId);

    Task<UserCustomObjectLibraryDto> UpdateCustomObjectScalePresets(string customObjectId, UpdateCustomObjectScalePresetsRequestDto request);

    void StartScaleEdit(CustomObjectScaleEditMode mode, int presetIndex = -1);
    void ExitScaleEdit();

    CustomObjectScaleEditMode GetScaleEditMode();
    int GetScaleEditPresetIndex();
    Vector3Data GetScaleBeingEdited();

    bool GetProportionalScale();
    bool ToggleProportionalScale();
}