using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class CustomObjectPresenter : MonoBehaviour
{
    private EditCustomObjectScaleUsecase _editCustomObjectScaleUsecase;
    private GetCustomObjectUsecase _getCustomObjectUsecase;
    private LoadCustomObjectGlbUsecase _loadCustomObjectGlbUsecase;
    private LoadCustomObjectPreviewPhotoUsecase _loadCustomObjectPreviewPhotoUsecase;

    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void SetUsecases(
        EditCustomObjectScaleUsecase editCustomObjectScaleUsecase,
        GetCustomObjectUsecase getCustomObjectUsecase,
        LoadCustomObjectGlbUsecase loadCustomObjectGlbUsecase,
        LoadCustomObjectPreviewPhotoUsecase loadCustomObjectPreviewPhotoUsecase
    )
    {
        _editCustomObjectScaleUsecase = editCustomObjectScaleUsecase;
        _getCustomObjectUsecase = getCustomObjectUsecase;
        _loadCustomObjectGlbUsecase = loadCustomObjectGlbUsecase;
        _loadCustomObjectPreviewPhotoUsecase = loadCustomObjectPreviewPhotoUsecase;
    }

    public Task EditCustomObjectScale(string customObjectId, Vector3Data scale)
    {
        return _editCustomObjectScaleUsecase.EditCustomObjectScale(customObjectId, scale);
    }

    public CustomObjectListItemDto GetCustomObject()
    {
        return _getCustomObjectUsecase.GetCustomObject();
    }

    public Sprite GetCustomObjectPreviewImage()
    {
        return _getCustomObjectUsecase.GetCustomObjectPreviewImage();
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

    // Add Listeners

    public void AddListenerOnCustomObjectScaleEdited(Action<EventArgs> listener)
    {
        _editCustomObjectScaleUsecase.OnChange(listener);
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

    public void RemoveListenerOnCustomObjectScaleEdited(Action<EventArgs> listener)
    {
        _editCustomObjectScaleUsecase.RemoveListener(listener);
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