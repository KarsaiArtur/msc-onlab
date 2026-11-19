using UnityEngine;

public class AppInit : MonoBehaviour
{
    public static AppInit Instance { get; private set; }

    public TutorialObjectPresenter TutorialObjectPresenter { get; private set; }
    public TargetAreaPresenter TargetAreaPresenter { get; private set; }
    public TutorialTaskPresenter TutorialTaskPresenter { get; private set; }
    public TutorialPresenter TutorialPresenter { get; private set; }
    public PartyPresenter PartyPresenter { get; private set; }
    public PlayerPresenter PlayerPresenter { get; private set; }
    public FriendsPresenter FriendsPresenter { get; private set; }
    public CustomObjectPresenter CustomObjectPresenter { get; private set; }
    public TutorialSharePresenter TutorialSharePresenter { get; private set; }
    public TutorialTimePresenter TutorialTimePresenter { get; private set; }
    public ProfilePresenter ProfilePresenter { get; private set; }
    public CustomObjectSharePresenter CustomObjectSharePresenter { get; private set; }

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Initialize();
    }

    public void Initialize()
    {
        //Repositories
        var tutorialObjectRepository = new Repository<TutorialObjectDto>();
        var targetAreaRepository = new Repository<TargetAreaDto>();
        var tutorialTaskRepository = new Repository<TutorialTaskDto>();
        var deletedTutorialObjectRepository = new Repository<TutorialObjectDto>();
        var deletedTargetAreaRepository = new Repository<TargetAreaDto>();
        var deletedTutorialTaskRepository = new Repository<TutorialTaskDto>();
        var partyRepository = new Repository<PartyMemberDto>();
        var friendRepository = new Repository<FriendDto>();
        var tutorialSharedUserRepository = new Repository<TutorialSharedUserDto>();
        var customObjectSharedUserRepository = new Repository<CustomObjectSharedUserDto>();

        //Providers
        var newAuthTokenProvider = new AuthTokenProvider();

        //Services
        var newApiService = new ApiService(newAuthTokenProvider);
        var newHttpClientService = new HttpClientService(newApiService);
        var newPlayerService = new PlayerService(newHttpClientService, newAuthTokenProvider);
        var newLocalStorageService = new LocalStorageService();
        var newTutorialObjectService = new TutorialObjectService(tutorialObjectRepository, deletedTutorialObjectRepository);
        var newTutorialTaskService = new TutorialTaskService(tutorialTaskRepository, deletedTutorialTaskRepository);
        var newInteractiveObjectService = new InteractiveObjectService(tutorialObjectRepository, targetAreaRepository);
        var newTargetAreaService = new TargetAreaService(targetAreaRepository, deletedTargetAreaRepository);
        var newTutorialService = new TutorialService(newLocalStorageService, newHttpClientService, newPlayerService);
        var newTutorialListService = new TutorialListService(newLocalStorageService, newHttpClientService, newPlayerService);
        var newPartyService = new PartyService(partyRepository, newHttpClientService);
        var newFriendsService = new FriendsService(newHttpClientService);
        var newCustomObjectService = new CustomObjectService(newHttpClientService);
        var newCustomObjectListService = new CustomObjectListService(newHttpClientService);
        var newScreenshotService = new ScreenshotService();
        var newTutorialShareService = new TutorialShareService(newHttpClientService, tutorialSharedUserRepository);
        var newTutorialTimeService = new TutorialTimeService(newHttpClientService);
        var newProfileService = new ProfileService(newHttpClientService);
        var newCustomObjectShareService = new CustomObjectShareService(newHttpClientService, customObjectSharedUserRepository);

        //Usecases
        var newToggleGravityUsecase = new ToggleGravityUsecase(newTutorialObjectService);
        var newPhaseThroughUsecase = new TogglePhaseThroughUsecase(newTutorialObjectService);
        var newSelectInteractiveObjectUsecase = new SelectInteractiveObjectUsecase(newInteractiveObjectService);
        var newAddTutorialObjectUsecase = new AddTutorialObjectUsecase(newTutorialObjectService);
        var newAddTargetAreaUsecase = new AddTargetAreaUsecase(newTargetAreaService);
        var newRemoveTargetAreaUsecase = new RemoveTargetAreaUsecase(newTargetAreaService);
        var newToggleTutorialObjectLockedUsecase = new ToggleTutorialObjectLockedUsecase(newTutorialObjectService);
        var newToggleTargetAreaLockedUsecase = new ToggleTargetAreaLockedUsecase(newTargetAreaService);
        var newToggleTargetAreaVisibleUsecase = new ToggleTargetAreaVisibleUsecase(newTargetAreaService);
        var newRemoveTutorialObjectUsecase = new RemoveTutorialObjectUsecase(newTutorialObjectService);
        var newToggleHoldableByUserUsecase = new ToggleHoldableByUserUsecase(newTutorialObjectService);
        var newToggleIsConvexUsecase = new ToggleIsConvexUsecase(newTutorialObjectService);
        var newGetTutorialObjectUsecase = new GetTutorialObjectUsecase(newTutorialObjectService);
        var newGetShowTargetAreasUsecase = new GetShowTargetAreasUsecase(newTutorialObjectService);
        var newGetTargetAreaUsecase = new GetTargetAreaUsecase(newTargetAreaService);
        var newToggleTargetAreaUsecase = new ToggleTargetAreaUsecase(newTutorialObjectService);
        var newSetTutorialObjectNameUsecase = new SetTutorialObjectNameUsecase(newTutorialObjectService);
        var newSetTutorialObjectTagUsecase = new SetTutorialObjectTagUsecase(newTutorialObjectService);
        var newSetTaskIdUsecase = new SetTaskIdUsecase(newTutorialObjectService);
        var newChangeObjectsInsideUsecase = new ChangeObjectsInsideUsecase(newTargetAreaService);
        var newSetTargetAreaTransformUsecase = new SetTargetAreaTransformUsecase(newTargetAreaService);
        var newSetTutorialObjectTransformUsecase = new SetTutorialObjectTransformUsecase(newTutorialObjectService);
        var newAddTutorialTaskUsecase = new AddTutorialTaskUsecase(newTutorialTaskService, newPlayerService, newPartyService);
        var newRemoveTutorialTaskUsecase = new RemoveTutorialTaskUsecase(newTutorialTaskService);
        var newMoveTutorialTaskUsecase = new MoveTutorialTaskUsecase(newTutorialTaskService);
        var newGetTutorialTaskUsecase = new GetTutorialTaskUsecase(newTutorialTaskService);
        var newSetActiveTaskUsecase = new SetActiveTaskUsecase(newTutorialTaskService);
        var newSetActiveTargetAreasUsecase = new SetActiveTargetAreasUsecase(newTargetAreaService);
        var newCheckTaskCompletionUsecase = new CheckTaskCompletionUsecase(newTutorialTaskService);
        var newToggleDetectModeUsecase = new ToggleDetectModeUsecase(newTutorialTaskService);
        var newToggleCollisionDetectModeUsecase = new ToggleCollisionDetectModeUsecase(newTutorialTaskService);
        var newChangeTargetNumberUsecase = new ChangeTargetNumberUsecase(newTutorialTaskService);
        var newSetTutorialTaskNameUsecase = new SetTutorialTaskNameUsecase(newTutorialTaskService);
        var newSetTutorialTaskTagUsecase = new SetTutorialTaskTagUsecase(newTutorialTaskService);
        var newSetTutorialTaskDescriptionUsecase = new SetTutorialTaskDescriptionUsecase(newTutorialTaskService);
        var newSaveTutorialUsecase = new SaveTutorialUsecase(newTutorialService, newTutorialTaskService, newTutorialObjectService, newTargetAreaService, newInteractiveObjectService);
        var newLoadTutorialUsecase = new LoadTutorialUsecase(newTutorialService, newTutorialTaskService, newTutorialObjectService, newTargetAreaService, newPlayerService, newPartyService);
        var newSetTutorialUsecase = new SetTutorialUsecase(newTutorialService);
        var newGetTutorialUsecase = new GetTutorialUsecase(newTutorialService, newTutorialListService, newPlayerService);
        var newCreateNewPartyUsecase = new CreateNewPartyUsecase(newPartyService, newPlayerService, newTutorialService);
        var newAddPlayerUsecase = new AddPlayerUsecase(newPartyService, newPlayerService);
        var newRemovePlayerUsecase = new RemovePlayerUsecase(newPartyService);
        var newGetPartyDataUsecase = new GetPartyDataUsecase(newPartyService, newPlayerService);
        var newLoginUsecase = new LoginUsecase(newPlayerService);
        var newGetCurrentPlayerUsecase = new GetCurrentPlayerUsecase(newPlayerService);
        var newSetRoleUsecase = new SetRoleUsecase(newPartyService);
        var newIsAuthenticatedUsecase = new IsAuthenticatedUsecase(newPlayerService);
        var newLogoutUsecase = new LogoutUsecase(newPlayerService, newPartyService);
        var newRefreshCurrentPlayerUsecase = new RefreshCurrentPlayerUsecase(newPlayerService);
        var newDownloadTutorialUsecase = new DownloadTutorialUsecase(newTutorialService);
        var newDeleteTutorialLocallyUsecase = new DeleteTutorialLocallyUsecase(newTutorialService);
        var newSetTutorialModeUsecase = new TutorialModeUsecase(newTutorialService);
        var newLoadedClientsUsecase = new LoadedClientsUsecase(newTutorialService);
        var newUploadTutorialUsecase = new UploadTutorialUsecase(newTutorialService);
        var newAddTutorialToLibraryUsecase = new AddTutorialToLibraryUsecase(newTutorialService);
        var newUnaddTutorialFromLibraryUsecase = new UnaddTutorialFromLibraryUsecase(newTutorialService);
        var newToggleTutorialPublishedUsecase = new ToggleTutorialPublishedUsecase(newTutorialService);
        var newAddNextTaskIdUsecase = new AddNextTaskIdUsecase(newTutorialTaskService);
        var newSetTutorialTaskIsFirstUsecase = new SetTutorialTaskIsFirstUsecase(newTutorialTaskService);
        var newLoadCustomObjectPreviewPhotoUsecase = new LoadCustomObjectPreviewPhotoUsecase(newCustomObjectService);
        var newTakeTutorialScreenshotUseCase = new TakeTutorialScreenshotUseCase(newScreenshotService, newTutorialService);
        var newLoadTutorialPreviewUsecase = new LoadTutorialPreviewPhotoUsecase(newTutorialService, newPlayerService);
        var newDeleteTutorialScreenshotUsecase = new DeleteTutorialScreenshotUsecase(newTutorialService);
        var newShareTutorialWithUserUsecase = new ShareTutorialUsecase(newTutorialShareService, newTutorialService);
        var newToggleTutorialAccessLevelUsecase = new ToggleTutorialAccessLevelUsecase(newTutorialShareService, newTutorialService);
        var newListSharedUsersForTutorialUsecase = new ListSharedUsersForTutorialUsecase(newTutorialShareService);
        var newRemoveTutorialShareUsecase = new RemoveTutorialShareUsecase(newTutorialShareService, newTutorialService);
        var newSearchFriendsUsecase = new SearchFriendsUsecase(newTutorialShareService);
        var newToggleTutorialObjectProportionalScaleUsecase = new ToggleTutorialobjectProportionalScaleUsecase(newTutorialObjectService);
        var newToggleTargetAreaProportionalScaleUsecase = new ToggleTargetAreaProportionalScaleUsecase(newTargetAreaService);
        var newSetSpawnPointUsecase = new SetSpawnPointUsecase(newTutorialService);
        var newToggleTutorialIsCoopUsecase = new ToggleTutorialIsCoopUsecase(newTutorialService);
        var newStartTutorialTimeUsecase = new StartTutorialTimeUsecase(newTutorialTimeService, newTutorialService, newPartyService);
        var newSaveTaskTimeUsecase = new SaveTaskTimeUsecase(newTutorialTimeService);
        var newGetTaskTimeUsecase = new GetTutorialTimeUsecase(newTutorialTimeService);
        var newSearchUsersUsecase = new SearchUsersUsecase(newFriendsService);
        var newGetFriendRelationsUsecase = new GetFriendRelationsUsecase(newFriendsService);
        var newSetSearchTextUsecase = new SetSearchTextUsecase(newFriendsService);
        var newRemoveFriendInviteUsecase = new RemoveFriendInviteUsecase(newFriendsService);
        var newCancelFriendInviteUsecase = new CancelFriendInviteUsecase(newFriendsService);
        var newAcceptFriendInviteUsecase = new AcceptFriendInviteUsecase(newFriendsService);
        var newRejectFriendInviteUsecase = new RejectFriendInviteUsecase(newFriendsService);
        var newSendFriendInviteUsecase = new SendFriendInviteUsecase(newFriendsService);
        var newLoadFriendInviteCountsUsecase = new LoadFriendInviteCountsUsecase(newFriendsService);
        var newSetAvatarIconUsecase = new SetAvatarIconUsecase(newProfileService);
        var newSetUserUsecase = new SetUserUsecase(newProfileService, newPlayerService);
        var newSetAvatarColorUsecase = new SetAvatarColorUsecase(newProfileService);
        var newSetAvatarColorTargetUsecase = new SetAvatarColorTargetUsecase(newProfileService);
        var newSetUserNameUsecase = new SetUserNameUsecase(newProfileService);
        var newSaveProfileUsecase = new SaveProfileUsecase(newProfileService);
        var newGetUserTutorialsStatisticsUsecase = new GetUserTutorialsStatisticsUsecase(newProfileService);
        var newGetCustomObjectUsecase = new GetCustomObjectUsecase(newCustomObjectService, newCustomObjectListService);
        var newLoadGlbUseCase = new LoadCustomObjectGlbUsecase(newCustomObjectService);
        var newEditCustomObjectScaleUsecase = new EditCustomObjectScaleUsecase(newCustomObjectService);
        var newGetCustomObjectByIdUsecase = new GetCustomObjectByIdUsecase(newCustomObjectService);
        var newSetCustomObjectUsecase = new SetCustomObjectUsecase(newCustomObjectService);
        var newLoadCustomObjectGlbUsecase = new LoadCustomObjectGlbUsecase(newCustomObjectService);
        var newToggleCustomObjectPublishedUsecase = new ToggleCustomObjectPublishedUsecase(newCustomObjectService);
        var newAddCustomObjectToLibraryUsecase = new AddCustomObjectToLibraryUsecase(newCustomObjectService);
        var newUnaddCustomObjectFromLibraryUsecase = new UnaddCustomObjectFromLibraryUsecase(newCustomObjectService);
        var newUpdateCustomObjectScalePresetsUsecase = new UpdateCustomObjectScalePresetsUsecase(newCustomObjectService);
        var newCustomObjectScaleEditorUsecase = new CustomObjectScaleEditorUsecase(newCustomObjectService, newEditCustomObjectScaleUsecase, newUpdateCustomObjectScalePresetsUsecase);
        var newSetPlayerTypeUsecase = new SetPlayerTypeUsecase(newPartyService);
        var newShareCustomObjectWithUserUsecase = new ShareCustomObjectUsecase(newCustomObjectShareService, newCustomObjectService);
        var newToggleCustomObjectAccessLevelUsecase = new ToggleCustomObjectAccessLevelUsecase(newCustomObjectShareService, newCustomObjectService);
        var newListSharedUsersForCustomObjectUsecase = new ListSharedUsersForCustomObjectUsecase(newCustomObjectShareService);
        var newRemoveCustomObjectShareUsecase = new RemoveCustomObjectShareUsecase(newCustomObjectShareService, newCustomObjectService);
        var newAcceptPartyInviteUsecase = new AcceptPartyInviteUsecase(newPartyService);
        var newRejectPartyInviteUsecase = new RejectPartyInviteUsecase(newPartyService);
        var newSendPartyInviteUsecase = new SendPartyInviteUsecase(newPartyService);
        var newGetPartyInviteDataUsecase = new GetPartyInviteDataUsecase(newPartyService);
        var newSetPartyInviteSearchTextUsecase = new SetPartyInviteSearchTextUsecase(newPartyService);
        var newToggleTutorialModeUsecase = new ToggleTutorialModeUsecase(newPartyService);
        var newTogglePrivateLobbyUsecase = new TogglePrivateLobbyUsecase(newPartyService);
        var newSetPartyStateUsecase = new SetPartyStateUsecase(newPartyService);
        var newToggleTutorialIsFinalizedUsecase = new ToggleTutorialIsFinalizedUsecase(newTutorialService);
        var newPingTypeUsecase = new PingTypeUsecase(newTutorialService);
        var newTogglePingModeUsecase = new TogglePingModeUsecase(newTutorialService);
        var newPrepareTutorialGuideUsecase = new PrepareTutorialGuideUsecase(newTutorialService);
        var newSetTutorialTitleUsecase = new SetTutorialTitleUsecase(newTutorialService);
        var newSetTutorialDescriptionUsecase = new SetTutorialDescriptionUsecase(newTutorialService);

        //Presenters
        GameObject tutorialObjectPresenterObj = new GameObject("TutorialObjectPresenter");
        TutorialObjectPresenter = tutorialObjectPresenterObj.AddComponent<TutorialObjectPresenter>();
        TutorialObjectPresenter.SetUsecases
        (
            newToggleGravityUsecase,
            newPhaseThroughUsecase,
            newSelectInteractiveObjectUsecase,
            newAddTutorialObjectUsecase,
            newToggleTutorialObjectLockedUsecase,
            newRemoveTutorialObjectUsecase,
            newToggleHoldableByUserUsecase,
            newToggleIsConvexUsecase,
            newGetTutorialObjectUsecase,
            newToggleTargetAreaUsecase,
            newSetTutorialObjectNameUsecase,
            newSetTutorialObjectTagUsecase,
            newSetTaskIdUsecase,
            newSetTutorialObjectTransformUsecase,
            newGetShowTargetAreasUsecase,
            newToggleTutorialObjectProportionalScaleUsecase
        );
        GameObject targetAreaPresenterObj = new GameObject("TargetAreaPresenter");
        TargetAreaPresenter = targetAreaPresenterObj.AddComponent<TargetAreaPresenter>();
        TargetAreaPresenter.SetUsecases
        (
            newSelectInteractiveObjectUsecase,
            newAddTargetAreaUsecase,
            newRemoveTargetAreaUsecase,
            newToggleTargetAreaLockedUsecase,
            newToggleTargetAreaVisibleUsecase,
            newToggleTargetAreaUsecase,
            newGetTargetAreaUsecase,
            newChangeObjectsInsideUsecase,
            newSetTargetAreaTransformUsecase,
            newSetActiveTargetAreasUsecase,
            newToggleTargetAreaProportionalScaleUsecase
        );
        GameObject tutorialTaskPresenterObj = new GameObject("TutorialTaskPresenter");
        TutorialTaskPresenter = tutorialTaskPresenterObj.AddComponent<TutorialTaskPresenter>();
        TutorialTaskPresenter.SetUsecases
        (
            newAddTutorialTaskUsecase,
            newRemoveTutorialTaskUsecase,
            newMoveTutorialTaskUsecase,
            newGetTutorialTaskUsecase,
            newSetActiveTaskUsecase,
            newCheckTaskCompletionUsecase,
            newToggleDetectModeUsecase,
            newToggleCollisionDetectModeUsecase,
            newChangeTargetNumberUsecase,
            newSetTutorialTaskNameUsecase,
            newSetTutorialTaskTagUsecase,
            newSetTutorialTaskDescriptionUsecase,
            newAddNextTaskIdUsecase,
            newSetTutorialTaskIsFirstUsecase
        );
        GameObject tutorialPresenterObj = new GameObject("TutorialPresenter");
        TutorialPresenter = tutorialPresenterObj.AddComponent<TutorialPresenter>();
        TutorialPresenter.SetUsecases
        (
            newSaveTutorialUsecase,
            newSetTutorialUsecase,
            newGetTutorialUsecase,
            newLoadTutorialUsecase,
            newDeleteTutorialLocallyUsecase,
            newSetTutorialModeUsecase,
            newDownloadTutorialUsecase,
            newLoadedClientsUsecase,
            newUploadTutorialUsecase,
            newAddTutorialToLibraryUsecase,
            newUnaddTutorialFromLibraryUsecase,
            newToggleTutorialPublishedUsecase,
            newTakeTutorialScreenshotUseCase,
            newLoadTutorialPreviewUsecase,
            newDeleteTutorialScreenshotUsecase,
            newSetSpawnPointUsecase,
            newToggleTutorialIsCoopUsecase,
            newToggleTutorialIsFinalizedUsecase,
            newPingTypeUsecase,
            newTogglePingModeUsecase,
            newPrepareTutorialGuideUsecase,
            newSetTutorialTitleUsecase,
            newSetTutorialDescriptionUsecase
        );
        GameObject partyPresenterObj = new GameObject("PartyPresenter");
        PartyPresenter = partyPresenterObj.AddComponent<PartyPresenter>();
        PartyPresenter.SetUsecases
        (
            newCreateNewPartyUsecase,
            newRemovePlayerUsecase,
            newAddPlayerUsecase,
            newGetPartyDataUsecase,
            newSetRoleUsecase,
            newSetPlayerTypeUsecase,
            newGetPartyInviteDataUsecase,
            newSetPartyInviteSearchTextUsecase,
            newSendPartyInviteUsecase,
            newAcceptPartyInviteUsecase,
            newRejectPartyInviteUsecase,
            newToggleTutorialModeUsecase,
            newTogglePrivateLobbyUsecase,
            newSetPartyStateUsecase
        );
        GameObject playerPresenterObj = new GameObject("PlayerPresenter");
        PlayerPresenter = playerPresenterObj.AddComponent<PlayerPresenter>();
        PlayerPresenter.SetUsecases
        (
            newLoginUsecase,
            newGetCurrentPlayerUsecase,
            newIsAuthenticatedUsecase,
            newLogoutUsecase,
            newRefreshCurrentPlayerUsecase
        );
        GameObject friendsPresenterObj = new GameObject("FriendsPresenter");
        FriendsPresenter = friendsPresenterObj.AddComponent<FriendsPresenter>();
        FriendsPresenter.SetUsecases
        (
            newGetFriendRelationsUsecase,
            newSearchUsersUsecase,
            newSetSearchTextUsecase,
            newSendFriendInviteUsecase,
            newAcceptFriendInviteUsecase,
            newRejectFriendInviteUsecase,
            newRemoveFriendInviteUsecase,
            newCancelFriendInviteUsecase,
            newLoadFriendInviteCountsUsecase
        );
        GameObject customObjectPresenterObj = new GameObject("CustomObjectPresenter");
        CustomObjectPresenter = customObjectPresenterObj.AddComponent<CustomObjectPresenter>();
        CustomObjectPresenter.SetUsecases
        (
            newEditCustomObjectScaleUsecase,
            newGetCustomObjectUsecase,
            newGetCustomObjectByIdUsecase,
            newSetCustomObjectUsecase,
            newLoadCustomObjectGlbUsecase,
            newLoadCustomObjectPreviewPhotoUsecase,
            newToggleCustomObjectPublishedUsecase,
            newAddCustomObjectToLibraryUsecase,
            newUnaddCustomObjectFromLibraryUsecase,
            newUpdateCustomObjectScalePresetsUsecase,
            newCustomObjectScaleEditorUsecase
        );
        GameObject tutorialSharePresenterObj = new GameObject("TutorialSharePresenter");
        TutorialSharePresenter = tutorialSharePresenterObj.AddComponent<TutorialSharePresenter>();
        TutorialSharePresenter.SetUsecases
        (
            newShareTutorialWithUserUsecase,
            newToggleTutorialAccessLevelUsecase,
            newListSharedUsersForTutorialUsecase,
            newRemoveTutorialShareUsecase,
            newSearchFriendsUsecase
        );
        GameObject tutorialTimePresenterObj = new GameObject("TutorialTimePresenter");
        TutorialTimePresenter = tutorialTimePresenterObj.AddComponent<TutorialTimePresenter>();
        TutorialTimePresenter.SetUsecases
        (
            newStartTutorialTimeUsecase,
            newSaveTaskTimeUsecase,
            newGetTaskTimeUsecase
        );
        GameObject profilePresenterObj = new GameObject("ProfilePresenter");
        ProfilePresenter = profilePresenterObj.AddComponent<ProfilePresenter>();
        ProfilePresenter.SetUsecases
        (
            newSetAvatarIconUsecase,
            newSetAvatarColorUsecase,
            newSetUserUsecase,
            newSetAvatarColorTargetUsecase,
            newSetUserNameUsecase,
            newSaveProfileUsecase,
            newGetUserTutorialsStatisticsUsecase
        );
        GameObject customObjectSharePresenterObj = new GameObject("CustomObjectSharePresenter");
        CustomObjectSharePresenter = customObjectSharePresenterObj.AddComponent<CustomObjectSharePresenter>();
        CustomObjectSharePresenter.SetUsecases
        (
            newShareCustomObjectWithUserUsecase,
            newToggleCustomObjectAccessLevelUsecase,
            newListSharedUsersForCustomObjectUsecase,
            newRemoveCustomObjectShareUsecase,
            newSearchFriendsUsecase
        );
        PlayerPresenter.AutoLogin();
    }
}