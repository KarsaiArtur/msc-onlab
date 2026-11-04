using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class CustomObjectPresenter : MonoBehaviour
{
    private EditCustomObjectScaleUsecase _editCustomObjectScaleUsecase;
    private GetCustomObjectUsecase _getCustomObjectUsecase;
    private GetCustomObjectByIdUsecase _getCustomObjectByIdUsecase;
    private SetCustomObjectUsecase _setCustomObjectUsecase;
    private LoadCustomObjectGlbUsecase _loadCustomObjectGlbUsecase;
    private LoadCustomObjectPreviewPhotoUsecase _loadCustomObjectPreviewPhotoUsecase;
    private ToggleCustomObjectPublishedUsecase _toggleCustomObjectPublishedUsecase;
    private AddCustomObjectToLibraryUsecase _addCustomObjectToLibraryUsecase;
    private UnaddCustomObjectFromLibraryUsecase _unaddCustomObjectFromLibraryUsecase;
    private UpdateCustomObjectScalePresetsUsecase _updateCustomObjectScalePresetsUsecase;
    private CustomObjectScaleEditorUsecase _scaleEditorUsecase;

    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void SetUsecases(
        EditCustomObjectScaleUsecase editCustomObjectScaleUsecase,
        GetCustomObjectUsecase getCustomObjectUsecase,
        GetCustomObjectByIdUsecase getCustomObjectByIdUsecase,
        SetCustomObjectUsecase setCustomObjectUsecase,
        LoadCustomObjectGlbUsecase loadCustomObjectGlbUsecase,
        LoadCustomObjectPreviewPhotoUsecase loadCustomObjectPreviewPhotoUsecase,
        ToggleCustomObjectPublishedUsecase toggleCustomObjectPublishedUsecase,
        AddCustomObjectToLibraryUsecase addCustomObjectToLibraryUsecase,
        UnaddCustomObjectFromLibraryUsecase unaddCustomObjectFromLibraryUsecase,
        UpdateCustomObjectScalePresetsUsecase updateCustomObjectScalePresetsUsecase,
        CustomObjectScaleEditorUsecase scaleEditorUsecase
    )
    {
        _editCustomObjectScaleUsecase = editCustomObjectScaleUsecase;
        _getCustomObjectUsecase = getCustomObjectUsecase;
        _getCustomObjectByIdUsecase = getCustomObjectByIdUsecase;
        _setCustomObjectUsecase = setCustomObjectUsecase;
        _loadCustomObjectGlbUsecase = loadCustomObjectGlbUsecase;
        _loadCustomObjectPreviewPhotoUsecase = loadCustomObjectPreviewPhotoUsecase;
        _toggleCustomObjectPublishedUsecase = toggleCustomObjectPublishedUsecase;
        _addCustomObjectToLibraryUsecase = addCustomObjectToLibraryUsecase;
        _unaddCustomObjectFromLibraryUsecase = unaddCustomObjectFromLibraryUsecase;
        _updateCustomObjectScalePresetsUsecase = updateCustomObjectScalePresetsUsecase;
        _scaleEditorUsecase = scaleEditorUsecase;
    }

    public void SetCustomObject(CustomObjectListItemDto customObject)
    {
        _setCustomObjectUsecase.SetCustomObject(customObject);
    }

    public CustomObjectListItemDto GetCustomObject()
    {
        return _getCustomObjectUsecase.GetCustomObject();
    }

    public Sprite GetCustomObjectPreviewImage()
    {
        return _getCustomObjectUsecase.GetCustomObjectPreviewImage();
    }

    public Task<CustomObjectListItemDto> GetCustomObjectById(string customObjectId)
    {
        return _getCustomObjectByIdUsecase.GetCustomObjectById(customObjectId);
    }

    public Task EditCustomObjectScale(string customObjectId, Vector3Data scale)
    {
        return _editCustomObjectScaleUsecase.EditCustomObjectScale(customObjectId, scale);
    }

    public Task<bool> ToggleCustomObjectPublished(string customObjectId)
    {
        return _toggleCustomObjectPublishedUsecase.ToggleCustomObjectPublished(customObjectId);
    }

    public Task<List<CustomObjectListItemDto>> ListCustomObjects()
    {
        return _getCustomObjectUsecase.ListCustomObjects();
    }

    public Task<List<CustomObjectListItemDto>> ListCustomObjectsForUser()
    {
        return _getCustomObjectUsecase.ListCustomObjectsForUser();
    }

    public Task<List<CustomObjectListItemDto>> ListAddedCustomObjectsForUser()
    {
        return _getCustomObjectUsecase.ListAddedCustomObjectsForUser();
    }

    public Task<List<CustomObjectListItemDto>> ListCustomObjectsForEditor()
    {
        return _getCustomObjectUsecase.ListCustomObjectsForEditor();
    }

    public Task LoadCustomObjectPreviewPhotos(List<CustomObjectListItemDto> customObjects)
    {
        return _loadCustomObjectPreviewPhotoUsecase.LoadCustomObjectPreviews(customObjects);
    }

    public Task LoadSelectedCustomObjectPreviewPhoto(CustomObjectListItemDto customObject)
    {
        return _loadCustomObjectPreviewPhotoUsecase.LoadCustomObjectPreview(customObject);
    }

    public Task<byte[]> LoadCustomObjectGlb(string customObjectId)
    {
        return _loadCustomObjectGlbUsecase.LoadCustomObjectGlb(customObjectId);
    }

    public Task AddCustomObjectToLibrary(string customObjectId)
    {
        return _addCustomObjectToLibraryUsecase.AddCustomObjectToLibrary(customObjectId);
    }

    public Task UnaddCustomObjectFromLibrary(string customObjectId)
    {
        return _unaddCustomObjectFromLibraryUsecase.UnaddCustomObjectFromLibrary(customObjectId);
    }

    public Task UpdateCustomObjectScalePresets(string customObjectId, List<Vector3Data> scalePresets)
    {
        return _updateCustomObjectScalePresetsUsecase.UpdateScalePresets(customObjectId, scalePresets);
    }

    public Task AddCustomObjectScalePreset(string customObjectId, Vector3Data scale)
    {
        return _updateCustomObjectScalePresetsUsecase.AddPreset(customObjectId, scale);
    }

    public Task EditCustomObjectScalePreset(string customObjectId, int index, Vector3Data scale)
    {
        return _updateCustomObjectScalePresetsUsecase.EditPreset(customObjectId, index, scale);
    }

    public Task DeleteCustomObjectScalePreset(string customObjectId, int index)
    {
        return _updateCustomObjectScalePresetsUsecase.DeletePreset(customObjectId, index);
    }

    public void StartEditDefaultSize()
    {
        _scaleEditorUsecase.StartEditDefaultSize();
    }

    public void StartEditPreset(int index)
    {
        _scaleEditorUsecase.StartEditPreset(index);
    }

    public CustomObjectScaleEditMode GetScaleEditMode()
    {
        return _scaleEditorUsecase.GetEditMode();
    }

    public int GetScaleEditPresetIndex()
    {
        return _scaleEditorUsecase.GetPresetIndex();
    }

    public Vector3Data GetScaleBeingEdited()
    {
        return _scaleEditorUsecase.GetSelectedScale();
    }

    public bool GetProportionalScale()
    {
        return _scaleEditorUsecase.GetProportionalScale();
    }

    public bool ToggleProportionalScale()
    {
        return _scaleEditorUsecase.ToggleProportionalScale();
    }

    public Task SaveEditedScale(Vector3Data scale)
    {
        return _scaleEditorUsecase.Save(scale);
    }

    public void ExitScaleEdit()
    {
        _scaleEditorUsecase.Exit();
    }

    // Add Listeners

    public void AddListenerOnCustomObjectSet(Action<CustomObjectSetEventArgs> listener)
    {
        _setCustomObjectUsecase.OnChange(listener);
    }

    public void AddListenerOnCustomObjectScaleEdited(Action<EventArgs> listener)
    {
        _editCustomObjectScaleUsecase.OnChange(listener);
    }

    public void AddListenerOnCustomObjectPublishedToggled(Action<CustomObjectPublishedToggledEventArgs> listener)
    {
        _toggleCustomObjectPublishedUsecase.OnChange(listener);
    }

    public void AddListenerOnCustomObjectAdded(Action<EventArgs> listener)
    {
        _addCustomObjectToLibraryUsecase.OnChange(listener);
    }

    public void AddListenerOnCustomObjectUnadded(Action<EventArgs> listener)
    {
        _unaddCustomObjectFromLibraryUsecase.OnChange(listener);
    }

    public void AddListenerOnCustomObjectScalePresetsUpdated(Action<EventArgs> listener)
    {
        _updateCustomObjectScalePresetsUsecase.OnChange(listener);
    }

    public void AddListenerOnCustomObjectPreviewLoaded(Action<CustomObjectPreviewPhotoLoadedEventArgs> listener)
    {
        _loadCustomObjectPreviewPhotoUsecase.OnChange(listener);
    }

    public void AddListenerOnSelectedCustomObjectPreviewLoaded(Action<CustomObjectPreviewPhotoLoadedEventArgs> listener)
    {
        _loadCustomObjectPreviewPhotoUsecase.OnSelectedCustomObjectPreviewPhotoChanged(listener);
    }

    // Remove Listeners

    public void RemoveListenerOnCustomObjectSet(Action<CustomObjectSetEventArgs> listener)
    {
        _setCustomObjectUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnCustomObjectScaleEdited(Action<EventArgs> listener)
    {
        _editCustomObjectScaleUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnCustomObjectPublishedToggled(Action<CustomObjectPublishedToggledEventArgs> listener)
    {
        _toggleCustomObjectPublishedUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnCustomObjectAdded(Action<EventArgs> listener)
    {
        _addCustomObjectToLibraryUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnCustomObjectUnadded(Action<EventArgs> listener)
    {
        _unaddCustomObjectFromLibraryUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnCustomObjectScalePresetsUpdated(Action<EventArgs> listener)
    {
        _updateCustomObjectScalePresetsUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnCustomObjectPreviewLoaded(Action<CustomObjectPreviewPhotoLoadedEventArgs> listener)
    {
        _loadCustomObjectPreviewPhotoUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnSelectedCustomObjectPreviewLoaded(Action<CustomObjectPreviewPhotoLoadedEventArgs> listener)
    {
        _loadCustomObjectPreviewPhotoUsecase.RemoveSelectedCustomObjectPreviewPhotoLoadedListener(listener);
    }
}