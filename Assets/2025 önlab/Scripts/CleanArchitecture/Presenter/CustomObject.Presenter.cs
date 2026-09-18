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
    private ListCustomObjectsUsecase _listCustomObjectsUsecase;
    private LoadGlbUseCase _loadGlbUseCase;
    public void SetUsecases(
        EditCustomObjectScaleUsecase editCustomObjectScaleUsecase,
        ListCustomObjectsUsecase listCustomObjectsUsecase,
        LoadGlbUseCase loadGlbUseCase
    )
    {
        _editCustomObjectScaleUsecase = editCustomObjectScaleUsecase;
        _listCustomObjectsUsecase = listCustomObjectsUsecase;
        _loadGlbUseCase = loadGlbUseCase;
    }

    public async Task EditCustomObjectScale(string customObjectId, Scale scale)
    {
        await _editCustomObjectScaleUsecase.EditCustomObjectScale(customObjectId, scale);
    }

    public async Task<List<IHCustomObject>> ListCustomObjects()
    {
        return await _listCustomObjectsUsecase.ListCustomObjects();
    }

    public async Task<byte[]> LoadGlb(string customObjectId)
    {
        return await _loadGlbUseCase.ListCustomObjects(customObjectId);
    }

    //Add Listeners
    public void AddListenerOnCustomObjectScaleEdited(Action<EventArgs> listener)
    {
        _editCustomObjectScaleUsecase.OnChange(listener);
    }

    //Remove Listeners
    public void RemoveListenerOnCustomObjectScaleEdited(Action<EventArgs> listener)
    {
        _editCustomObjectScaleUsecase.RemoveListener(listener);
    }
}