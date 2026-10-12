using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class CustomObjectPresenter : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    private EditCustomObjectScaleUsecase _editCustomObjectScaleUsecase;
    private GetCustomObjectDataUsecase _getCustomObjectDataUsecase;
    private ListCustomObjectsUsecase _listCustomObjectsUsecase;
    private LoadGlbUseCase _loadGlbUseCase;
    private LoadCustomObjectPreviewPhotoUsecase _loadCustomObjectPreviewPhotoUsecase;
    public void SetUsecases(
        EditCustomObjectScaleUsecase editCustomObjectScaleUsecase,
        GetCustomObjectDataUsecase getCustomObjectDataUsecase,
        ListCustomObjectsUsecase listCustomObjectsUsecase,
        LoadGlbUseCase loadGlbUseCase,
        LoadCustomObjectPreviewPhotoUsecase loadCustomObjectPreviewPhotoUsecase
    )
    {
        _editCustomObjectScaleUsecase = editCustomObjectScaleUsecase;
        _getCustomObjectDataUsecase = getCustomObjectDataUsecase;
        _listCustomObjectsUsecase = listCustomObjectsUsecase;
        _loadGlbUseCase = loadGlbUseCase;
        _loadCustomObjectPreviewPhotoUsecase = loadCustomObjectPreviewPhotoUsecase;
    }

    public async Task EditCustomObjectScale(string customObjectId, Vector3Data scale)
    {
        await _editCustomObjectScaleUsecase.EditCustomObjectScale(customObjectId, scale);
    }

    public async Task<IHCustomObject> GetCustomObjectData(string customObjectId)
    {
        return await _getCustomObjectDataUsecase.GetCustomObjectData(customObjectId);
    }

    public async Task<List<IHCustomObject>> ListCustomObjects()
    {
        return await _listCustomObjectsUsecase.ListCustomObjects();
    }

    public async Task LoadCustomObjectPreviewPhotos(List<string> customObjectIds)
    {
        await _loadCustomObjectPreviewPhotoUsecase.LoadCustomObjectPreviews(customObjectIds);
    }

    public async Task<byte[]> LoadGlb(string customObjectId)
    {
        return await _loadGlbUseCase.LoadGlb(customObjectId);
    }

    //Add Listeners
    public void AddListenerOnCustomObjectScaleEdited(Action<EventArgs> listener)
    {
        _editCustomObjectScaleUsecase.OnChange(listener);
    }

    public void AddListenerOnCustomObjectPreviewLoaded(Action<CustomObjectPreviewPhotoLoadedEventArgs> listener)
    {
        _loadCustomObjectPreviewPhotoUsecase.OnChange(listener);
    }

    //Remove Listeners
    public void RemoveListenerOnCustomObjectScaleEdited(Action<EventArgs> listener)
    {
        _editCustomObjectScaleUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnCustomObjectPreviewLoaded(Action<CustomObjectPreviewPhotoLoadedEventArgs> listener)
    {
        _loadCustomObjectPreviewPhotoUsecase.RemoveListener(listener);
    }
}