using LLMUnity;
using Mirror;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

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
    private TakeTutorialScreenshotUseCase _takeTutorialScreenshotUseCase;
    private LoadTutorialPreviewPhotoUsecase _loadTutorialPreviewPhotoUsecase;
    private DeleteTutorialScreenshotUsecase _deleteTutorialScreenshotUsecase;
    private SetSpawnPointUsecase _setSpawnPointUsecase;
    private ToggleTutorialIsCoopUsecase _toggleTutorialIsCoopUsecase;
    private ToggleTutorialIsFinalizedUsecase _toggleTutorialIsFinalizedUsecase;
    private PingTypeUsecase _pingTypeUsecase;
    private TogglePingModeUsecase _togglePingModeUsecase;
    private PrepareTutorialGuideUsecase _prepareTutorialGuideUsecase;
    private SetTutorialTitleUsecase _setTutorialTitleUsecase;
    private SetTutorialDescriptionUsecase _setTutorialDescriptionUsecase;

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
        ToggleTutorialPublishedUsecase toggleTutorialPublishedUsecase,
        TakeTutorialScreenshotUseCase takeTutorialScreenshotUseCase,
        LoadTutorialPreviewPhotoUsecase loadTutorialPreviewUsecase,
        DeleteTutorialScreenshotUsecase deleteTutorialScreenshotUsecase,
        SetSpawnPointUsecase setSpawnPointUsecase,
        ToggleTutorialIsCoopUsecase toggleTutorialIsCoopUsecase,
        ToggleTutorialIsFinalizedUsecase toggleTutorialIsFinalizedUsecase,
        PingTypeUsecase pingTypeUsecase,
        TogglePingModeUsecase togglePingModeUsecase,
        PrepareTutorialGuideUsecase prepareTutorialGuideUsecase,
        SetTutorialTitleUsecase setTutorialTitleUsecase,
        SetTutorialDescriptionUsecase setTutorialDescriptionUsecase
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
        _takeTutorialScreenshotUseCase = takeTutorialScreenshotUseCase;
        _loadTutorialPreviewPhotoUsecase = loadTutorialPreviewUsecase;
        _deleteTutorialScreenshotUsecase = deleteTutorialScreenshotUsecase;
        _setSpawnPointUsecase = setSpawnPointUsecase;
        _toggleTutorialIsCoopUsecase = toggleTutorialIsCoopUsecase;
        _toggleTutorialIsFinalizedUsecase = toggleTutorialIsFinalizedUsecase;
        _pingTypeUsecase = pingTypeUsecase;
        _togglePingModeUsecase = togglePingModeUsecase;
        _prepareTutorialGuideUsecase = prepareTutorialGuideUsecase;
        _setTutorialTitleUsecase = setTutorialTitleUsecase;
        _setTutorialDescriptionUsecase = setTutorialDescriptionUsecase;
    }

    public void StartTutorialEditor()
    {
        SetTutorialMode(TutorialMode.Editor);
        NetworkManager.singleton.ServerChangeScene("TutorialEditor");
    }

    public async void StartTutorialPlayMode()
    {
        SetTutorialMode(TutorialMode.Play);
        SelectTransformGizmo.Instance.DisableRuntimeTransformGameObj();
        ObjectManager.Instance.ClearAllObjects();

        NetworkManager.singleton.ServerChangeScene("TutorialPlayMode");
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

    public void SetPreviewImage(byte[] imageBytes)
    {
        _setTutorialUsecase.SetPreviewImage(imageBytes);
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

    public async Task TakeTutorialScreenshot(Camera camera)
    {
        await _takeTutorialScreenshotUseCase.TakeTutorialScreenshot(camera);
    }

    public void ApplySynchronizedScreenshot(byte[] screenshot)
    {
        _takeTutorialScreenshotUseCase.ApplySynchronizedScreenshot(screenshot);
    }
    
    public async Task LoadTutorialPreviewPhotos(List<TutorialDto> tutorialDtos)
    {
        await _loadTutorialPreviewPhotoUsecase.LoadTutorialPreviews(tutorialDtos);
    }

    public void LoadTutorialPreviewPhoto(TutorialDto tutorialDto)
    {
        _loadTutorialPreviewPhotoUsecase.LoadTutorialPreview(tutorialDto);
    }

    public byte[] GetTutorialPreviewImage()
    {
        return _getTutorialUsecase.GetTutorialPreviewImage();
    }

    public void DeleteTutorialScreenshot()
    {
        _deleteTutorialScreenshotUsecase.DeleteTutorialScreenshot();
    }

    public void SetSpawnPoint(Vector3Data spawnPoint)
    {
        _setSpawnPointUsecase.SetSpawnPoint(spawnPoint);
    }

    public void ChangeSpawnPosition(Vector3 desiredPosition, bool isLobby, bool useSpawnPoint)
    {
        StartCoroutine(ResetXROrigin(desiredPosition, isLobby, useSpawnPoint));
    }

    public void ToggleIsCoop()
    {
        _toggleTutorialIsCoopUsecase.ToggleTutorialIsCoop();
    }

    public void SetIsCoop(bool isCoop)
    {
        _toggleTutorialIsCoopUsecase.SetTutorialIsCoop(isCoop);
    }

    public void ToggleIsFinalized()
    {
        _toggleTutorialIsFinalizedUsecase.ToggleTutorialIsFinalized();
    }

    public void SetIsFinalized(bool isFinalized)
    {
        _toggleTutorialIsFinalizedUsecase.SetTutorialIsFinalized(isFinalized);
    }

    private IEnumerator ResetXROrigin(Vector3 desiredPosition, bool isLobby, bool useSpawnPoint)
    {
        yield return null;

        GameObject xRRig;
        if (isLobby)
        {
            xRRig = GameObject.FindGameObjectWithTag("LobbyRig");
        }
        else
        {
            xRRig = GameObject.FindGameObjectWithTag("XRRig");
        }

        if (useSpawnPoint)
        {
            var tutorial = GetTutorial();
            if (tutorial != null && tutorial.spawnPosition != null)
            {
                desiredPosition = tutorial.spawnPosition.ToVector3();
            }
        }

        var mainCameraPos = xRRig.GetComponentInChildren<Camera>().transform.position;
        var newPos = Vector3.zero - mainCameraPos + desiredPosition;
        xRRig.transform.position = new Vector3(newPos.x, 0, newPos.z);

        var leftControllerParent = GameObject.FindGameObjectWithTag("LeftControllerRoot").transform;
        var rightControllerParent = GameObject.FindGameObjectWithTag("RightControllerRoot").transform;

        if (GetTutorialMode() == TutorialMode.Play)
        {
            leftControllerParent.GetComponentInChildren<XRDirectInteractor>().gameObject.SetActive(true);
            rightControllerParent.GetComponentInChildren<XRDirectInteractor>().gameObject.SetActive(true);
            var playerType = AppInit.Instance.PartyPresenter.GetPartyMembers().FirstOrDefault(p => p.id == AppInit.Instance.PlayerPresenter.GetCurrentPlayer().id).coopTaskPlayerType;
            var playerRole = AppInit.Instance.PartyPresenter.GetPartyMembers().FirstOrDefault(p => p.id == AppInit.Instance.PlayerPresenter.GetCurrentPlayer().id).role;
            
            if (playerRole == PartyRole.Teacher)
            {
                SetIteractionLayers(leftControllerParent, rightControllerParent, null, "HoldableByPlayerOne");
                SetIteractionLayers(leftControllerParent, rightControllerParent, null, "HoldableByPlayerTwo");
                SetIteractionLayers(leftControllerParent, rightControllerParent, null, "InteractiveObject");
            }
            else if (playerType == CoopTaskPlayerType.PLAYER_ONE)
            {
                SetIteractionLayers(leftControllerParent, rightControllerParent, "HoldableByPlayerOne", "HoldableByPlayerTwo");
            }
            else if (playerType == CoopTaskPlayerType.PLAYER_TWO)
            {
                SetIteractionLayers(leftControllerParent, rightControllerParent, "HoldableByPlayerTwo", "HoldableByPlayerOne");
            }
        }
        else
        {
            leftControllerParent.GetComponentInChildren<XRDirectInteractor>().gameObject.SetActive(false);
            rightControllerParent.GetComponentInChildren<XRDirectInteractor>().gameObject.SetActive(false);
        }
    }

    void SetIteractionLayers(Transform leftControllerParent, Transform rightControllerParent, string maskToAdd, string maskToRemove)
    {
        var addMask = string.IsNullOrEmpty(maskToAdd) ? (InteractionLayerMask)0 : (InteractionLayerMask)InteractionLayerMask.GetMask(maskToAdd);
        var removeMask = string.IsNullOrEmpty(maskToRemove) ? (InteractionLayerMask)0 : (InteractionLayerMask)InteractionLayerMask.GetMask(maskToRemove);

        var leftDirectInteractor = leftControllerParent.GetComponentInChildren<XRDirectInteractor>();
        var leftRayInteractor = leftControllerParent.GetComponentInChildren<CustomXRRayInteractor>();
        var rightDirectInteractor = rightControllerParent.GetComponentInChildren<XRDirectInteractor>();
        var rightRayInteractor = rightControllerParent.GetComponentInChildren<CustomXRRayInteractor>();

        leftDirectInteractor.interactionLayers = (leftDirectInteractor.interactionLayers & ~removeMask) | addMask;
        leftRayInteractor.interactionLayers = (leftRayInteractor.interactionLayers & ~removeMask) | addMask;
        rightDirectInteractor.interactionLayers = (rightDirectInteractor.interactionLayers & ~removeMask) | addMask;
        rightRayInteractor.interactionLayers = (rightRayInteractor.interactionLayers & ~removeMask) | addMask;
    }

    public void SetPingType(PingType pingType)
    {
        _pingTypeUsecase.SetPingType(pingType);
    }

    public PingType GetPingType()
    {
        return _pingTypeUsecase.GetPingType();
    }

    public void TogglePingMode()
    {
        _togglePingModeUsecase.TogglePingMode();
    }

    public bool IsPingModeActive()
    {
        return _togglePingModeUsecase.IsPingModeActive();
    }
    
    public void PrepareTutorialGuide()
    {
        RAG rag = GameObject.FindGameObjectWithTag("RAG").GetComponent<RAG>();
        _prepareTutorialGuideUsecase.PrepareTutorialGuide(rag);
    }

    public void SetTutorialGuide(string guide)
    {
        RAG rag = GameObject.FindGameObjectWithTag("RAG").GetComponent<RAG>();
        _prepareTutorialGuideUsecase.SetTutorialGuide(rag, guide);
    }

    public bool IsGuideAvailable()
    {
        return _prepareTutorialGuideUsecase.IsGuideAvailable();
    }

    public void SetTutorialTitle(string title)
    {
        _setTutorialTitleUsecase.SetTutorialTitle(title);
    }

    public void SetTutorialDescription(string description)
    {
        _setTutorialDescriptionUsecase.SetTutorialDescription(description);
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

    public void AddListenerOnTutorialPreviewImageSet(Action<TutorialPreviewImageSetEventArgs> listener)
    {
        _setTutorialUsecase.OnPreviewImageSet(listener);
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

    public void AddListenerOnTutorialScreenshotTaken(Action<TutorialScreenshotTakenEventArgs> listener)
    {
        _takeTutorialScreenshotUseCase.OnChange(listener);
    }

    public void AddListenerOnTutorialTakeScreenshotRequested(Action<EventArgs> listener)
    {
        _takeTutorialScreenshotUseCase.OnTutorialTakeScreenshotRequestedChanged(listener);
    }

    public void AddListenerOnTutorialPreviewPhotoLoaded(Action<TutorialPreviewPhotoLoadedEventArgs> listener)
    {
        _loadTutorialPreviewPhotoUsecase.OnChange(listener);
    }

    public void AddListenerOnSelectedTutorialPreviewPhotoLoaded(Action<TutorialPreviewPhotoLoadedEventArgs> listener)
    {
        _loadTutorialPreviewPhotoUsecase.OnSelectedTutorialPreviewPhotoChanged(listener);
    }

    public void AddListenerOnTutorialScreenshotDeleted(Action<EventArgs> listener)
    {
        _deleteTutorialScreenshotUsecase.OnChange(listener);
    }
    
    public void AddListenerOnSpawnPointChanged(Action<Vector3Data> listener)
    {
        _setSpawnPointUsecase.OnChange(listener);
    }
    
    public void AddListenerOnIsCoopChanged(Action<bool> listener)
    {
        _toggleTutorialIsCoopUsecase.OnChange(listener);
    }

    public void AddListenerOnPingModeChanged(Action<bool> listener)
    {
        _togglePingModeUsecase.OnChange(listener);
    }
    
    public void AddListenerOnIsFinalizedChanged(Action<bool> listener)
    {
        _toggleTutorialIsFinalizedUsecase.OnChange(listener);
    }
    
    public void AddListenerOnTutorialGuidePrepared(Action<string> listener)
    {
        _prepareTutorialGuideUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialTitleChanged(Action<string> listener)
    {
        _setTutorialTitleUsecase.OnChange(listener);
    }

    public void AddListenerOnTutorialDescriptionChanged(Action<string> listener)
    {
        _setTutorialDescriptionUsecase.OnChange(listener);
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

    public void RemoveListenerOnTutorialPreviewImageSet(Action<TutorialPreviewImageSetEventArgs> listener)
    {
        _setTutorialUsecase.RemovePreviewImageSetListener(listener);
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

    public void RemoveListenerOnTutorialScreenshotTaken(Action<TutorialScreenshotTakenEventArgs> listener)
    {
        _takeTutorialScreenshotUseCase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialTakeScreenshotRequested(Action<EventArgs> listener)
    {
        _takeTutorialScreenshotUseCase.RemoveTutorialTakeScreenshotRequestedListener(listener);
    }

    public void RemoveListenerOnTutorialPreviewPhotoLoaded(Action<TutorialPreviewPhotoLoadedEventArgs> listener)
    {
        _loadTutorialPreviewPhotoUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnSelectedTutorialPreviewPhotoLoaded(Action<TutorialPreviewPhotoLoadedEventArgs> listener)
    {
        _loadTutorialPreviewPhotoUsecase.RemoveSelectedTutorialPreviewPhotoLoadedListener(listener);
    }

    public void RemoveListenerOnTutorialScreenshotDeleted(Action<EventArgs> listener)
    {
        _deleteTutorialScreenshotUsecase.RemoveListener(listener);
    }
    
    public void RemoveListenerOnSpawnPointChanged(Action<Vector3Data> listener)
    {
        _setSpawnPointUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnIsCoopChanged(Action<bool> listener)
    {
        _toggleTutorialIsCoopUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnIsFinalizedChanged(Action<bool> listener)
    {
        _toggleTutorialIsFinalizedUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnPingModeChanged(Action<bool> listener)
    {
        _togglePingModeUsecase.RemoveListener(listener);
    }
    
    public void RemoveListenerOnTutorialGuidePrepared(Action<string> listener)
    {
        _prepareTutorialGuideUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialTitleChanged(Action<string> listener)
    {
        _setTutorialTitleUsecase.RemoveListener(listener);
    }

    public void RemoveListenerOnTutorialDescriptionChanged(Action<string> listener)
    {
        _setTutorialDescriptionUsecase.RemoveListener(listener);
    }
}