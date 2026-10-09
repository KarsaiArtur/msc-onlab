using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class TutorialPresenter : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }
    
    private SaveTutorialUsecase _saveTutorialUsecase;
    private SetTutorialUsecase _setTutorialUsecase;
    private GetTutorialUsecase _getTutorialUsecase;
    private LoadTutorialUsecase _loadTutorialUsecase;
    private DownloadTutorialUsecase _downloadTutorialUsecase;
    private DeleteTutorialLocallyUsecase _deleteTutorialLocallyUsecase;
    private TutorialModeUsecase _tutorialModeUsecase;
    private LoadedClientsUsecase _loadedClientsUsecase;
    private UploadTutorialUsecase _uploadTutorialUsecase;
    private AddTutorialToLibraryUsecase _addTutorialToLibraryUsecase;
    private UnaddTutorialFromLibraryUsecase _unaddTutorialFromLibraryUsecase;
    private ToggleTutorialPublishedUsecase _toggleTutorialPublishedUsecase;

    public void SetUsecases
    (
        SaveTutorialUsecase saveUsecase,
        SetTutorialUsecase setTutorialUsecase,
        GetTutorialUsecase getTutorialUsecase,
        LoadTutorialUsecase loadTutorialUsecase,
        DeleteTutorialLocallyUsecase deleteTutorialLocallyUsecase,
        TutorialModeUsecase tutorialModeUsecase,
        DownloadTutorialUsecase downloadTutorialUsecase,
        LoadedClientsUsecase loadedClientsUsecase,
        UploadTutorialUsecase uploadTutorialUsecase,
        AddTutorialToLibraryUsecase addTutorialToLibraryUsecase,
        UnaddTutorialFromLibraryUsecase unaddTutorialFromLibraryUsecase,
        ToggleTutorialPublishedUsecase toggleTutorialPublishedUsecase
    )
    {
        _saveTutorialUsecase = saveUsecase;
        _setTutorialUsecase = setTutorialUsecase;
        _getTutorialUsecase = getTutorialUsecase;
        _loadTutorialUsecase = loadTutorialUsecase;
        _deleteTutorialLocallyUsecase = deleteTutorialLocallyUsecase;
        _downloadTutorialUsecase = downloadTutorialUsecase;
        _tutorialModeUsecase = tutorialModeUsecase;
        _loadedClientsUsecase = loadedClientsUsecase;
        _uploadTutorialUsecase = uploadTutorialUsecase;
        _addTutorialToLibraryUsecase = addTutorialToLibraryUsecase;
        _unaddTutorialFromLibraryUsecase = unaddTutorialFromLibraryUsecase;
        _toggleTutorialPublishedUsecase = toggleTutorialPublishedUsecase;
    }

    public void SaveTutorialRequested()
    {
        _saveTutorialUsecase.SaveTutorialRequested();
    }

    public void SaveTutorial(SaveInteractiveObjectChildScaleDto saveDto = null)
    {
        _saveTutorialUsecase.SaveTutorial(saveDto);
    }

    public void LoadTutorial(string tutorialId)
    {
        _loadTutorialUsecase.LoadTutorial(tutorialId);
    }

    public void SetTutorial(TutorialDto tutorial)
    {
        _setTutorialUsecase.SetTutorial(tutorial);
    }

    public void SetTutorialAndNotify(TutorialDto tutorial)
    {
        _setTutorialUsecase.SetTutorialAndNotify(tutorial);
    }

    public TutorialDto GetTutorial()
    {
        return _getTutorialUsecase.GetTutorial();
    }

    public Task<List<TutorialDto>> GetUploadedTutorials()
    {
        return _getTutorialUsecase.GetUploadedTutorials();
    }

    public Task<List<TutorialDto>> ListTutorialsForUser()
    {
        return _getTutorialUsecase.ListTutorialsForUser();
    }

    public async Task DownloadTutorial(string tutorialId)
    {
        await _downloadTutorialUsecase.DownloadTutorial(tutorialId);
    }

    public async Task DeleteTutorialLocally(string tutorialId)
    {
        await _deleteTutorialLocallyUsecase.DeleteTutorialLocally(tutorialId);
    }

    public void SetTutorialMode(TutorialMode mode)
    {
        _tutorialModeUsecase.SetTutorialMode(mode);
    }

    public TutorialMode GetTutorialMode()
    {
        return _tutorialModeUsecase.GetTutorialMode();
    }

    public void IncrementLoadedClientCount()
    {
        _loadedClientsUsecase.IncrementLoadedClientCount();
    }

    public int GetLoadedClientCount()
    {
        return _loadedClientsUsecase.GetLoadedClientCount();
    }

    public void ClearLoadedClientCount()
    {
        _loadedClientsUsecase.ClearLoadedClientCount();
    }

    public async Task UploadTutorial()
    {
        await _uploadTutorialUsecase.UploadTutorial();
    }

    public async Task<List<TutorialDto>> ListAddedTutorialsForUser()
    {
        return await _getTutorialUsecase.ListAddedTutorialsForUser();
    }

    public async Task AddTutorialToLibrary(string tutorialId)
    {
        await _addTutorialToLibraryUsecase.AddTutorialToLibrary(tutorialId);
    }

    public async Task UnaddTutorialFromLibrary(string tutorialId)
    {
        await _unaddTutorialFromLibraryUsecase.UnaddTutorialFromLibrary(tutorialId);
    }

    public async Task ToggleTutorialPublished(string tutorialId)
    {
        await _toggleTutorialPublishedUsecase.ToggleTutorialPublished(tutorialId);
    }

    //Add Listeners

    public void AddListenerOnTutorialLoaded(Action<TutorialLoadedEventArgs> listener)
    {
        _loadTutorialUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialDownloaded(Action<EventArgs> listener)
    {
        _downloadTutorialUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialZipLocallyDeleted(Action<EventArgs> listener)
    {
        _deleteTutorialLocallyUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialModeChanged(Action<TutorialModeChangedEventArgs> listener)
    {
        _tutorialModeUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialSaveRequested(Action<TutorialSaveRequestedEventArgs> listener)
    {
        _saveTutorialUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialSet(Action<TutorialSetEventArgs> listener)
    {
        _setTutorialUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialSaved(Action<TutorialSavedEventArgs> listener)
    {
        _saveTutorialUsecase.OnSaved(listener);
    }

    public void AddListenerOnTutorialUploaded(Action<TutorialUploadedEventArgs> listener)
    {
        _uploadTutorialUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialPublishedToggled(Action<TutorialPublishToggledEventArgs> listener)
    {
        _toggleTutorialPublishedUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialAdded(Action<EventArgs> listener)
    {
        _addTutorialToLibraryUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialUnadded(Action<EventArgs> listener)
    {
        _unaddTutorialFromLibraryUsecase.OnChange(listener);
    }
    
    //Remove Listeners

    public void RemoveListenerOnTutorialLoaded(Action<TutorialLoadedEventArgs> listener)
    {
        _loadTutorialUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialDownloaded(Action<EventArgs> listener)
    {
        _downloadTutorialUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialZipLocallyDeleted(Action<EventArgs> listener)
    {
        _deleteTutorialLocallyUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialModeChanged(Action<TutorialModeChangedEventArgs> listener)
    {
        _tutorialModeUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialSaveRequested(Action<TutorialSaveRequestedEventArgs> listener)
    {
        _saveTutorialUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialSet(Action<TutorialSetEventArgs> listener)
    {
        _setTutorialUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialSaved(Action<TutorialSavedEventArgs> listener)
    {
        _saveTutorialUsecase.RemoveSavedListener(listener);
    }

    public void RemoveListenerOnTutorialUploaded(Action<TutorialUploadedEventArgs> listener)
    {
        _uploadTutorialUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialPublishedToggled(Action<TutorialPublishToggledEventArgs> listener)
    {
        _toggleTutorialPublishedUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialAdded(Action<EventArgs> listener)
    {
        _addTutorialToLibraryUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialUnadded(Action<EventArgs> listener)
    {
        _unaddTutorialFromLibraryUsecase.RemoveListener(listener);
    }
}