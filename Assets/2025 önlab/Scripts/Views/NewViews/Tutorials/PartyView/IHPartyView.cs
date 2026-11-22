using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using MetaVoiceChat.Input.Mic;
using Mirror;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHPartyView : InfoHubView
{
    [Header("Party Panels")]
    [SerializeField] private GameObject activePartyPanel;
    [SerializeField] private GameObject noPartyPanel;

    [Header("Party Members Tabs")]
    [SerializeField] private IHTabsView partyTabsView;
    [SerializeField] private InfoHubView partyMembersView;
    [SerializeField] private InfoHubView friendsForInviteView;

    [Header("Party Code")]
    [SerializeField] private TextMeshProUGUI partyCodeLabelText;
    [SerializeField] private GameObject partyCode;
    [SerializeField] private TextMeshProUGUI partyCodeText;

    [Header("Tutorial")]
    [SerializeField] private Image tutorialPreviewImage;
    [SerializeField] private Sprite defaultPreviewSprite;
    [SerializeField] private TextMeshProUGUI tutorialTitleText;
    [SerializeField] private TextMeshProUGUI tutorialDescriptionText;

    [Header("Mode Switch")]
    [SerializeField] private GameObject modeSwitch;
    [SerializeField] private Button modeSwitchButton;
    [SerializeField] TextMeshProUGUI editorModeLabel;
    [SerializeField] Image editorIcon;
    [SerializeField] TextMeshProUGUI playModeLabel;
    [SerializeField] Image playIcon;
    [SerializeField] Color disabledContentColor;

    [Header("Private Lobby Switch")]
    [SerializeField] private GameObject privateLobbySwitch;
    [SerializeField] private Button privateLobbySwitchButton;

    [Header("Party Actions")]
    [SerializeField] private Button startLobbyButton;
    [SerializeField] private Button leavePartyButton;
    [SerializeField] private Button disbandPartyButton;
    [SerializeField] private GameObject warningGameObject;

    [Header("Join Party")]
    [SerializeField] private TMP_InputField partyCodeInputField;
    [SerializeField] private Button joinPartyButton;

    [Header("Party Invites")]
    [SerializeField] private IHListView partyInvitesListView;
    [SerializeField] private TextMeshProUGUI partyInvitesCountText;

    [Header("Voice Chat")]
    [SerializeField] private TMP_Dropdown microphoneDropdown;

    private VcMicAudioInput micInput;
    private AudioSource audioSource;
    private List<string> microphoneDevices = new();

    private Coroutine microphoneInitializationCoroutine;
    private bool microphoneDropdownInitialized;
    private Sprite currentPreviewSprite;
    private bool partyTabsInitialized;
    private int partyInvitesRefreshVersion;

    public PartyPresenter partyPresenter => AppInit.Instance.PartyPresenter;
    public PlayerPresenter playerPresenter => AppInit.Instance.PlayerPresenter;
    public TutorialPresenter tutorialPresenter => AppInit.Instance.TutorialPresenter;
    public TutorialTaskPresenter tutorialTaskPresenter => AppInit.Instance.TutorialTaskPresenter;
    public PartyNetworkSync partyNetworkSync => PartyNetworkSync.Instance;

    private void Awake()
    {
        joinPartyButton.onClick.AddListener(JoinParty);

        leavePartyButton.onClick.AddListener(LeaveParty);
        disbandPartyButton.onClick.AddListener(DisbandParty);

        modeSwitchButton.onClick.AddListener(ToggleTutorialMode);
        privateLobbySwitchButton.onClick.AddListener(TogglePrivateLobby);
        startLobbyButton.onClick.AddListener(StartLobby);

        microphoneDropdown.onValueChanged.AddListener(
            OnMicrophoneDropdownChanged
        );
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        RefreshPartyInvites();

        if (partyPresenter.IsPartyActive())
        {
            BuildActivePartyView();
        }
        else
        {
            BuildNoPartyView();
        }
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
        BuildView(elements);
    }

    private void BuildActivePartyView()
    {
        UpdatePartyCodeVisibility();
        activePartyPanel.SetActive(true);
        noPartyPanel.SetActive(false);
        microphoneDropdown.gameObject.SetActive(true);

        StartMicrophoneInitialization();

        BuildPartyTabs();
        BuildPartyInformation();
        BuildTutorialInformation();
        BuildPartyActions();
    }

    private void BuildNoPartyView()
    {
        partyCodeLabelText.gameObject.SetActive(false);
        partyCode.gameObject.SetActive(false);
        microphoneDropdown.gameObject.SetActive(false);
        if (microphoneInitializationCoroutine != null)
        {
            StopCoroutine(microphoneInitializationCoroutine);
            microphoneInitializationCoroutine = null;
        }

        microphoneDropdownInitialized = false;

        micInput = null;
        audioSource = null;

        microphoneDevices.Clear();
        microphoneDropdown.ClearOptions();
        microphoneDropdown.interactable = false;
        activePartyPanel.SetActive(false);
        noPartyPanel.SetActive(true);
    }

    private void BuildPartyTabs()
    {
        var views = new List<InfoHubView>
        {
            partyMembersView
        };

        if (!partyPresenter.IsPrivateLobby() || partyPresenter.IsPartyLeader())
        {
            views.Add(friendsForInviteView);
        }

        bool tabsChanged = partyTabsView.SetViews(views);

        partyTabsView.gameObject.SetActive(true);

        if (!partyTabsInitialized)
        {
            partyTabsView.BuildView(new List<IHViewElement>());
            partyTabsInitialized = true;
            return;
        }

        if (!tabsChanged)
        {
            partyTabsView.ReBuildView(new List<IHViewElement>());
        }
    }

    private void BuildPartyInformation()
    {
        partyCodeText.text = partyPresenter.GetPartyCode();
    }

    private void BuildTutorialInformation()
    {
        var tutorial = tutorialPresenter.GetTutorial();

        if (tutorial == null)
        {
            tutorialTitleText.text = "";
            tutorialDescriptionText.text = "";

            SetPreviewImage((byte[])null);
            return;
        }

        tutorialTitleText.text = tutorial.title;
        tutorialDescriptionText.text = tutorial.description;

        SetPreviewImage(tutorialPresenter.GetTutorialPreviewImage());
    }

    private void SetPreviewImage(byte[] imageBytes)
    {
        ClearCurrentPreviewImage();

        tutorialPreviewImage.sprite = defaultPreviewSprite;

        if (imageBytes == null || imageBytes.Length == 0)
            return;

        var texture = new Texture2D(2, 2);

        if (!texture.LoadImage(imageBytes, true))
        {
            Destroy(texture);
            return;
        }

        currentPreviewSprite = Sprite.Create(
            texture,
            new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f)
        );

        tutorialPreviewImage.sprite = currentPreviewSprite;
    }

    private void SetPreviewImage(Sprite sprite)
    {
        if (sprite == null)
            return;

        ClearCurrentPreviewImage();

        currentPreviewSprite = sprite;
        tutorialPreviewImage.sprite = currentPreviewSprite;
    }

    private void ClearCurrentPreviewImage()
    {
        if (currentPreviewSprite == null)
            return;

        Destroy(currentPreviewSprite.texture);
        Destroy(currentPreviewSprite);

        currentPreviewSprite = null;
    }

    private void BuildPartyActions(bool animateModeSwitch = false)
    {
        bool isLeader = partyPresenter.IsPartyLeader();

        leavePartyButton.gameObject.SetActive(!isLeader);
        disbandPartyButton.gameObject.SetActive(isLeader);

        var tutorial = tutorialPresenter.GetTutorial();

        bool canPlay = tutorial != null && tutorial.isPlayable;
        bool canEdit = tutorial != null && (tutorial.hasEditAccess || tutorial.isOwned);

        bool isEditorMode = partyPresenter.IsEditorMode();
        bool isPrivateLobby = partyPresenter.IsPrivateLobby();

        modeSwitchButton.interactable = isLeader && canPlay && canEdit;
        privateLobbySwitchButton.interactable = isLeader;

        bool needsModeCorrection =
            (canEdit && !canPlay && !isEditorMode) ||
            (canPlay && !canEdit && isEditorMode);

        if (needsModeCorrection && isLeader && NetworkClient.active && partyNetworkSync != null)
        {
            partyNetworkSync.CmdToggleTutorialMode();
        }

        bool canStartLobby = isEditorMode ? canEdit : canPlay;

        startLobbyButton.interactable = isLeader && canStartLobby;

        ChangeModeSwitch(isEditorMode, animateModeSwitch);
        ChangePrivateLobbySwitch(isPrivateLobby, false);
        SetCanSaveTutorialTime();
    }
    

    private void SetCanSaveTutorialTime()
    {
        var isTutorialCoop = tutorialPresenter.GetTutorial()?.isCoop ?? false;
        var showWarning = false;
        
        if (isTutorialCoop)
        {
            var partyMembers = partyPresenter.GetPartyMembers();
            var hasNoTeacher = !partyMembers.Any(x => x.role == PartyRole.Teacher);
            var hasOneP1 = partyMembers.Count(x => x.role == PartyRole.Student && x.coopTaskPlayerType == CoopTaskPlayerType.PLAYER_ONE) == 1;
            var hasOneP2 = partyMembers.Count(x => x.role == PartyRole.Student && x.coopTaskPlayerType == CoopTaskPlayerType.PLAYER_TWO) == 1;
            showWarning = !(hasNoTeacher && hasOneP1 && hasOneP2);
        } else
        {
            var partyMembers = partyPresenter.GetPartyMembers();
            var hasNoTeacher = !partyMembers.Any(x => x.role == PartyRole.Teacher);
            var hasOnePlayer = partyMembers.Count(x => x.role == PartyRole.Student) == 1;
            showWarning = !(hasNoTeacher && hasOnePlayer);
        }
        warningGameObject.SetActive(showWarning);
    }

    private void JoinParty()
    {
        var partyCode = partyCodeInputField.text?.Trim();

        if (string.IsNullOrEmpty(partyCode))
            return;

        try
        {
            var manager = NetworkManager.singleton;

            if (manager == null)
            {
                Debug.LogError("NetworkManager nem található!");
                return;
            }

            var ip = PartyCodeUtility.Decode(partyCode);

            partyPresenter.SetEnteredPartyCode(partyCode);

            manager.networkAddress = ip;

            manager.StartClient();
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private void LeaveParty()
    {
        PartyLeaveManager.Leave();
    }

    private void DisbandParty()
    {
        PartyLeaveManager.Leave();
    }

    public void ToggleTutorialMode()
    {
        if (!partyPresenter.IsPartyLeader())
            return;

        var tutorial = tutorialPresenter.GetTutorial();

        if (tutorial == null)
            return;

        bool canPlay = tutorial.isPlayable;
        bool canEdit = tutorial.hasEditAccess || tutorial.isOwned;

        if (!canPlay || !canEdit)
            return;

        if (!NetworkClient.active)
            return;

        if (partyNetworkSync == null)
        {
            Debug.LogError("PartyNetworkSync nem található!");
            return;
        }

        partyNetworkSync.CmdToggleTutorialMode();
    }

    public void TogglePrivateLobby()
    {
        if (NetworkClient.active)
        {
            if (PartyNetworkSync.Instance == null)
            {
                Debug.LogError("PartyNetworkSync nem található!");
                return;
            }

            PartyNetworkSync.Instance.CmdTogglePrivateLobby();
            return;
        }
    }

    private void OnTutorialModeToggled(TutorialModeToggledEventArgs args)
    {
        ChangeModeSwitch(args.isEditorMode);
        BuildPartyActions(true);
    }

    private void OnPrivateLobbyToggled(PrivateLobbyToggledEventArgs args)
    {
        ChangePrivateLobbySwitch(args.isPrivateLobby);
        UpdatePartyCodeVisibility();
        BuildPartyTabs();
    }

    private void ChangeModeSwitch(bool isEditor, bool useAnimation = true)
    {
        var pos = isEditor ? 65 : -65;

        modeSwitch.transform.DOKill();
        modeSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        editorModeLabel.color = isEditor
                ? Color.white
                : disabledContentColor;

        playModeLabel.color = !isEditor
                ? Color.white
                : disabledContentColor;

        editorIcon.color = isEditor
                ? Color.white
                : disabledContentColor;
        
        playIcon.color = !isEditor
                ? Color.white
                : disabledContentColor;
    }

    private void ChangePrivateLobbySwitch(bool isPrivate, bool useAnimation = true)
    {
        var pos = isPrivate ? 8 : -8;

        privateLobbySwitch.transform.DOKill();
        privateLobbySwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);

        privateLobbySwitch.GetComponentInChildren<Image>().color =
            isPrivate ? Color.white : new Color(0.4f, 0.49f, 0.64f);
    }

    private void UpdatePartyCodeVisibility()
    {
        bool isLeader = partyPresenter.IsPartyLeader();
        bool isPrivate = partyPresenter.IsPrivateLobby();

        bool showPartyCode = !isPrivate || isLeader;

        partyCodeLabelText.gameObject.SetActive(showPartyCode);
        partyCode.SetActive(showPartyCode);
    }

    private void StartLobby()
    {
        if (!partyPresenter.IsPartyLeader())
            return;

        var tutorial = tutorialPresenter.GetTutorial();
        var isEditorMode = partyPresenter.IsEditorMode();

        if (tutorial == null)
            return;

        bool canPlay = tutorial.isPlayable;
        bool canEdit = tutorial.hasEditAccess || tutorial.isOwned;

        if (isEditorMode && !canEdit)
            return;

        if (!isEditorMode && !canPlay)
            return;

        if (isEditorMode)
        {
            tutorialPresenter.StartTutorialEditor();
        }
        else
        {
            tutorialPresenter.StartTutorialPlayMode();
        }
    }

    private async void RefreshPartyInvites()
    {
        if (partyInvitesListView == null)
            return;

        int version = ++partyInvitesRefreshVersion;

        try
        {
            var elements = await partyInvitesListView.GetElements();

            if (this == null ||
                version != partyInvitesRefreshVersion ||
                partyInvitesListView == null)
            {
                return;
            }

            partyInvitesCountText.text = elements.Count.ToString();

            partyInvitesListView.BuildView(elements);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private void OnPartyInviteAccepted(PartyInviteAcceptedEventArgs args)
    {
        RefreshPartyInvites();
    }

    private void OnPartyInviteRejected(PartyInviteRejectedEventArgs args)
    {
        RefreshPartyInvites();
    }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);

        partyTabsView.InitListeners(infoHub);

        partyPresenter.AddListenerOnPartyMemberAdded(OnPartyChanged);
        partyPresenter.AddListenerOnPartyCreated(OnPartyChanged);
        partyPresenter.AddListenerOnPartyMemberRemoved(OnPartyChanged);
        partyPresenter.AddListenerOnPartyMemberRoleChanged(OnPartyMemberRoleChanged);
        partyPresenter.AddListenerOnPartyMemberPlayerTypeChanged(OnPartyMemberPlayerTypeChanged);
        partyPresenter.AddListenerOnTutorialModeToggled(OnTutorialModeToggled);
        partyPresenter.AddListenerOnPrivateLobbyToggled(OnPrivateLobbyToggled);

        partyPresenter.AddListenerOnPartyInviteAccepted(OnPartyInviteAccepted);
        partyPresenter.AddListenerOnPartyInviteRejected(OnPartyInviteRejected);

        tutorialPresenter.AddListenerOnTutorialSet(OnTutorialSet);
        tutorialPresenter.AddListenerOnSelectedTutorialPreviewPhotoLoaded(
            OnSelectedTutorialPreviewPhotoLoaded
        );
        tutorialPresenter.AddListenerOnTutorialPreviewImageSet(
            OnTutorialPreviewImageSet
        );
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();

        partyTabsView.DisposeListeners();

        partyPresenter.RemoveListenerOnPartyMemberAdded(OnPartyChanged);
        partyPresenter.RemoveListenerOnPartyCreated(OnPartyChanged);
        partyPresenter.RemoveListenerOnPartyMemberRemoved(OnPartyChanged);
        partyPresenter.RemoveListenerOnPartyMemberRoleChanged(OnPartyMemberRoleChanged);
        partyPresenter.RemoveListenerOnPartyMemberPlayerTypeChanged(OnPartyMemberPlayerTypeChanged);
        partyPresenter.RemoveListenerOnTutorialModeToggled(OnTutorialModeToggled);
        partyPresenter.RemoveListenerOnPrivateLobbyToggled(OnPrivateLobbyToggled);

        partyPresenter.RemoveListenerOnPartyInviteAccepted(OnPartyInviteAccepted);
        partyPresenter.RemoveListenerOnPartyInviteRejected(OnPartyInviteRejected);

        tutorialPresenter.RemoveListenerOnTutorialSet(OnTutorialSet);
        tutorialPresenter.RemoveListenerOnSelectedTutorialPreviewPhotoLoaded(
            OnSelectedTutorialPreviewPhotoLoaded
        );
        tutorialPresenter.RemoveListenerOnTutorialPreviewImageSet(
            OnTutorialPreviewImageSet
        );

        partyInvitesRefreshVersion++;
    }

    private void OnPartyChanged(EventArgs args)
    {
        ReBuildView(new List<IHViewElement>());
    }

    private void OnPartyMemberRoleChanged(PartyMemberRoleChangedEventArgs args)
    {
        ReBuildView(new List<IHViewElement>());
    }

    private void OnPartyMemberPlayerTypeChanged(EventArgs args)
    {
        ReBuildView(new List<IHViewElement>());
    }

    private void OnTutorialSet(TutorialSetEventArgs args)
    {
        BuildTutorialInformation();
        BuildPartyActions();
    }

    private void OnSelectedTutorialPreviewPhotoLoaded(
        TutorialPreviewPhotoLoadedEventArgs args)
    {
        var tutorial = tutorialPresenter.GetTutorial();

        if (tutorial != null && tutorial.id == args.tutorialId)
        {
            SetPreviewImage(args.preview);
        }
    }

    private void OnTutorialPreviewImageSet(TutorialPreviewImageSetEventArgs args)
    {
        SetPreviewImage(args.previewImage);
    }

    public override void DestroyView()
    {
        partyInvitesRefreshVersion++;

        ClearCurrentPreviewImage();

        partyTabsView.DestroyView();
        partyInvitesListView.DestroyView();

        base.DestroyView();
    }

    private void OnDestroy()
    {
        leavePartyButton.onClick.RemoveListener(LeaveParty);
        disbandPartyButton.onClick.RemoveListener(DisbandParty);
        joinPartyButton.onClick.RemoveListener(JoinParty);

        microphoneDropdown.onValueChanged.RemoveListener(
            OnMicrophoneDropdownChanged
        );

        ClearCurrentPreviewImage();
    }

    private void StartMicrophoneInitialization()
    {
        if (microphoneDropdownInitialized ||
            microphoneInitializationCoroutine != null)
            return;

        microphoneInitializationCoroutine =
            StartCoroutine(InitializeMicrophoneDropdown());
    }

    private IEnumerator InitializeMicrophoneDropdown()
    {
        microphoneDropdown.interactable = false;

        Debug.Log("Microphone initialization started.");

        // Megvárjuk, amíg a lokális Mirror játékos létrejön.
        while (partyPresenter.IsPartyActive() &&
            (TestPlayer.LocalPlayer == null ||
                !TestPlayer.LocalPlayer.isLocalPlayer))
        {
            yield return null;
        }

        if (!partyPresenter.IsPartyActive())
        {
            microphoneInitializationCoroutine = null;
            yield break;
        }

        var localPlayer = TestPlayer.LocalPlayer;

        if (localPlayer == null)
        {
            microphoneInitializationCoroutine = null;
            yield break;
        }

        Debug.Log($"Local TestPlayer found: {localPlayer.name}");

        // Komponensek lekérése a lokális játékostól.
        micInput = localPlayer.GetComponentInChildren<VcMicAudioInput>();
        audioSource = localPlayer.GetComponentInChildren<AudioSource>();

        if (micInput == null)
        {
            Debug.LogError("VcMicAudioInput not found on local TestPlayer!");
            microphoneInitializationCoroutine = null;
            yield break;
        }

        // Megvárjuk a mikrofon inicializálását.
        while (partyPresenter.IsPartyActive() &&
            micInput != null &&
            !micInput.IsInitialized)
        {
            yield return null;
        }

        if (!partyPresenter.IsPartyActive() ||
            micInput == null ||
            micInput.Mic == null)
        {
            microphoneInitializationCoroutine = null;
            yield break;
        }

        Debug.Log("Microphone input initialized.");

        microphoneDevices = micInput.Mic.Devices
            .Where(device => !string.IsNullOrWhiteSpace(device))
            .Distinct()
            .ToList();

        Debug.Log($"Found microphones: {microphoneDevices.Count}");

        foreach (var device in microphoneDevices)
        {
            Debug.Log($"Available microphone: {device}");
        }

        microphoneDropdown.ClearOptions();

        if (microphoneDevices.Count == 0)
        {
            Debug.LogWarning("No microphones available!");
            microphoneInitializationCoroutine = null;
            yield break;
        }

        microphoneDropdown.AddOptions(microphoneDevices);

        int selectedIndex = microphoneDevices.IndexOf(
            micInput.ActiveDevice
        );

        if (selectedIndex < 0)
        {
            selectedIndex = microphoneDevices.FindIndex(
                device => device.IndexOf(
                    "broadcast",
                    StringComparison.OrdinalIgnoreCase
                ) >= 0
            );

            if (selectedIndex < 0)
                selectedIndex = 0;

            micInput.SetSelectedDevice(
                microphoneDevices[selectedIndex]
            );
        }

        microphoneDropdown.SetValueWithoutNotify(selectedIndex);
        microphoneDropdown.RefreshShownValue();
        microphoneDropdown.interactable = true;

        microphoneDropdownInitialized = true;
        microphoneInitializationCoroutine = null;

        Debug.Log($"ACTIVE MICROPHONE: {micInput.ActiveDevice}");
    }

    private void OnMicrophoneDropdownChanged(int index)
    {
        if (micInput == null)
            return;

        if (index < 0 || index >= microphoneDevices.Count)
            return;

        string selectedDevice = microphoneDevices[index];

        micInput.SetSelectedDevice(selectedDevice);

        Debug.Log($"Microphone changed to: {selectedDevice}");
    }
}