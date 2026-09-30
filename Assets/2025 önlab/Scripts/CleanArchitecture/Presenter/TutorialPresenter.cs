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
    
    private SaveTutorialUsecase _saveTutorialTaskUsecase;
    private SetTutorialUsecase _setTutorialTaskUsecase;
    private GetTutorialUsecase _getTutorialTaskUsecase;
    private LoadTutorialUsecase _loadTutorialTaskUsecase;
    private DownloadTutorialUsecase _downloadTutorialUsecase;
    private SaveTutorialZipLocallyUsecase _saveTutorialZipLocallyUsecase;
    private DeleteTutorialLocallyUsecase _deleteTutorialLocallyUsecase;
    private TutorialModeUsecase _tutorialModeUsecase;
    private LoadedClientsUsecase _loadedClientsUsecase;
    private UploadTutorialUsecase _uploadTutorialUsecase;

    public void SetUsecases
    (
        SaveTutorialUsecase saveUsecase,
        SetTutorialUsecase setTutorialTaskUsecase,
        GetTutorialUsecase getTutorialTaskUsecase,
        LoadTutorialUsecase loadTutorialTaskUsecase,
        SaveTutorialZipLocallyUsecase saveTutorialZipLocallyUsecase,
        DeleteTutorialLocallyUsecase deleteTutorialLocallyUsecase,
        TutorialModeUsecase tutorialModeUsecase,
        DownloadTutorialUsecase downloadTutorialUsecase,
        LoadedClientsUsecase loadedClientsUsecase,
        UploadTutorialUsecase uploadTutorialUsecase
    )
    {
        _saveTutorialTaskUsecase = saveUsecase;
        _setTutorialTaskUsecase = setTutorialTaskUsecase;
        _getTutorialTaskUsecase = getTutorialTaskUsecase;
        _loadTutorialTaskUsecase = loadTutorialTaskUsecase;
        _saveTutorialZipLocallyUsecase = saveTutorialZipLocallyUsecase;
        _deleteTutorialLocallyUsecase = deleteTutorialLocallyUsecase;
        _downloadTutorialUsecase = downloadTutorialUsecase;
        _tutorialModeUsecase = tutorialModeUsecase;
        _loadedClientsUsecase = loadedClientsUsecase;
        _uploadTutorialUsecase = uploadTutorialUsecase;
    }

    public void SaveTutorialRequested()
    {
        _saveTutorialTaskUsecase.SaveTutorialRequested();
    }

    public void SaveTutorial(SaveInteractiveObjectChildScaleDto saveDto = null)
    {
        _saveTutorialTaskUsecase.SaveTutorial(saveDto);
    }

    public void LoadTutorial(string tutorialId)
    {
        _loadTutorialTaskUsecase.LoadTutorial(tutorialId);
    }

    public void SetTutorial(TutorialDto tutorial)
    {
        _setTutorialTaskUsecase.SetTutorial(tutorial);
    }

    public TutorialDto GetTutorial()
    {
        return _getTutorialTaskUsecase.GetTutorial();
    }

    public List<TutorialDto> GetLocalTutorials()
    {
        return _getTutorialTaskUsecase.GetLocalTutorials();
    }

    public Task<List<TutorialDto>> GetUploadedTutorials()
    {
        return _getTutorialTaskUsecase.GetUploadedTutorials();
    }

    public async Task DownloadTutorial(string tutorialId)
    {
        await _downloadTutorialUsecase.DownloadTutorial(tutorialId);
    }

    public void SaveTutorialZipLocally(byte[] tutorialData, string tutorialId)
    {
        _saveTutorialZipLocallyUsecase.SaveTutorialZipLocally(tutorialData, tutorialId);
    }

    public void DeleteTutorialLocally(string tutorialId)
    {
        _deleteTutorialLocallyUsecase.DeleteTutorialLocally(tutorialId);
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

    public void UploadTutorial()
    {
        _uploadTutorialUsecase.UploadTutorial();
    }

    //Add Listeners

    public void AddListenerOnTutorialLoaded(Action<TutorialLoadedEventArgs> listener)
    {
        _loadTutorialTaskUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialDownloaded(Action<EventArgs> listener)
    {
        _downloadTutorialUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialZipLocallySaved(Action<EventArgs> listener)
    {
        _saveTutorialZipLocallyUsecase.OnChange(listener);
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
        _saveTutorialTaskUsecase.OnChange(listener);
    }
    
    //Remove Listeners

    public void RemoveListenerOnTutorialLoaded(Action<TutorialLoadedEventArgs> listener)
    {
        _loadTutorialTaskUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialDownloaded(Action<EventArgs> listener)
    {
        _downloadTutorialUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialZipLocallySaved(Action<EventArgs> listener)
    {
        _saveTutorialZipLocallyUsecase.RemoveListener(listener);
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
        _saveTutorialTaskUsecase.RemoveListener(listener);
    }
}