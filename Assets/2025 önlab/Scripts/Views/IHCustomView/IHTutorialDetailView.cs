using DG.Tweening;
using Mirror;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHTutorialDetailView : InfoHubView
{
    /// Details
    [SerializeField] SwitchViewButton shareManagerViewButton;
    [SerializeField] SwitchViewButton leaderboardViewButton;
    [SerializeField] SwitchViewButton goBackButton;
    [SerializeField] TextMeshProUGUI pageTitle;
    [SerializeField] TextMeshProUGUI tutorialTitleText;
    [SerializeField] Image tutorialPreviewImage;
    [SerializeField] TextMeshProUGUI tutorialDescriptionText;
    [SerializeField] TextMeshProUGUI tutorialMadeByText;
    [SerializeField] IHAvatarWidget tutorialMadeByAvatar;
    [SerializeField] TextMeshProUGUI tutorialLastUpdatedAtText;
    [SerializeField] TextMeshProUGUI tutorialLocalLastUpdatedAtText;
    [SerializeField] GameObject localVersionWidget;
    [SerializeField] Button updateLocalButton;

    /// Editing
    [SerializeField] TMP_InputField tutorialTitleField;
    [SerializeField] TMP_InputField tutorialDescriptionField;
    [SerializeField] GameObject tutorialPreviewImageGameObject;
    [SerializeField] Image tutorialPreviewImageField;
    [SerializeField] Button takeScreenshotButton;
    [SerializeField] Button deleteScreenshotButton;

    /// Actions
    [SerializeField] Button addTutorialButton;
    [SerializeField] Button startLobbyButton;
    [SerializeField] Button startPlaymodeButton;
    [SerializeField] Button installTutorialButton;
    [SerializeField] Button uninstallTutorialButton;
    [SerializeField] Button unaddTutorialButton;
    [SerializeField] GameObject removeButtons;
    [SerializeField] Button removeUnaddTutorialButton;
    [SerializeField] Button removeUninstallTutorialButton;
    [SerializeField] Button removeInstallTutorialButton;
    [SerializeField] GameObject notAddedInfoPanel;
    [SerializeField] GameObject notInstalledInfoPanel;
    [SerializeField] GameObject installedInfoPanel;
    [SerializeField] GameObject createTutorialInfoPanel;
    [SerializeField] GameObject setPreviewInfoPanel;
    [SerializeField] GameObject editableInfoPanel;
    [SerializeField] TextMeshProUGUI editTutorialMadeByText;
    [SerializeField] IHAvatarWidget editTutorialMadeByAvatar;
    [SerializeField] TextMeshProUGUI editTutorialLastUpdatedAtText;
    [SerializeField] TextMeshProUGUI editTutorialLastUpdatedAtLabel;
    [SerializeField] TextMeshProUGUI editTutorialLocalLastUpdatedAtText;
    [SerializeField] TextMeshProUGUI editTutorialLocalLastUpdatedAtLabel;
    [SerializeField] GameObject editLocalVersionWidget;
    [SerializeField] Button editUploadLocalButton;
    [SerializeField] Button editUpdateLocalButton;
    [SerializeField] Button saveTutorialButton;
    [SerializeField] GameObject editorSaveButtons;
    [SerializeField] Button editorSaveButton;
    [SerializeField] Button saveAndExitButton;
    [SerializeField] Button exitButton;
    [SerializeField] Button createButton;
    [SerializeField] GameObject tutorialInfoPanel;
    [SerializeField] GameObject tutorialEditPanel;
    [SerializeField] Color canUploadColor;
    [SerializeField] Color canUpdateLocalColor;
    [SerializeField] GameObject tutorialPublishSwitch;
    [SerializeField] Button tutorialPublishSwitchButton;
    [SerializeField] GameObject publishWidget;
    [SerializeField] Sprite defaultPreviewSprite;

    public TutorialPresenter tutorialPresenter 
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }
    public TutorialTaskPresenter tutorialTaskPresenter 
    {
        get
        {
            return AppInit.Instance.TutorialTaskPresenter;
        }
    }
    public PlayerPresenter playerPresenter 
    {
        get
        {
            return AppInit.Instance.PlayerPresenter;
        }
    }
    public PartyPresenter partyPresenter 
    {
        get
        {
            return AppInit.Instance.PartyPresenter;
        }
    }
    public TutorialNetworkSync tutorialNetworkSync 
    {
        get
        {
            return TutorialNetworkSync.Instance;
        }
    }
    
    private Sprite currentPreviewSprite;

    void Awake()
    {
        tutorialTitleField.onValueChanged.AddListener((value) =>
        {
            ChangeTutorialTitle(value);
        });
        tutorialDescriptionField.onValueChanged.AddListener((value) =>
        {
            ChangeTutorialDescription(value);
        });

        createButton.onClick.AddListener(Create);
        editUploadLocalButton.onClick.AddListener(UploadTutorial);
        updateLocalButton.onClick.AddListener(UpdateTutorial);
        editUpdateLocalButton.onClick.AddListener(UpdateTutorial);
        saveTutorialButton.onClick.AddListener(Save);
        editorSaveButton.onClick.AddListener(Save);
        exitButton.onClick.AddListener(Exit);
        saveAndExitButton.onClick.AddListener(SaveAndExit);
        startLobbyButton.onClick.AddListener(StartLobby);
        startPlaymodeButton.onClick.AddListener(StartPlayMode);
        takeScreenshotButton.onClick.AddListener(TakeScreenshot);
        deleteScreenshotButton.onClick.AddListener(DeleteScreenshot);
        addTutorialButton.onClick.AddListener(AddTutorial);
        unaddTutorialButton.onClick.AddListener(UnAddTutorial);
        removeUnaddTutorialButton.onClick.AddListener(UnAddTutorial);
        installTutorialButton.onClick.AddListener(InstallTutorial);
        uninstallTutorialButton.onClick.AddListener(UnInstallTutorial);
        removeInstallTutorialButton.onClick.AddListener(InstallTutorial);
        removeUninstallTutorialButton.onClick.AddListener(UnInstallTutorial);
        tutorialPublishSwitchButton.onClick.AddListener(ToggleTutorialPublished);
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        if (!IsInPlayMode() && !IsInTutorialEditor()) {
            BuildMainMenuView(elements);
        } else if (IsInTutorialEditor())
        {
            BuildEditorView();
        }
    }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);
        tutorialTaskPresenter.AddListenerOnAdded(OnTaskAdded);
        tutorialTaskPresenter.AddListenerOnRemoved(OnTaskRemoved);
        tutorialPresenter.AddListenerOnTutorialSet(OnTutorialSet);
        tutorialPresenter.AddListenerOnTutorialSaved(OnTutorialSaved);
        tutorialPresenter.AddListenerOnTutorialUploaded(OnTutorialUploaded);
        tutorialPresenter.AddListenerOnTutorialPublishedToggled(OnTutorialPublishedToggled);
        tutorialPresenter.AddListenerOnTutorialAdded(OnTutorialAdded);
        tutorialPresenter.AddListenerOnTutorialUnadded(OnTutorialUnadded);
        tutorialPresenter.AddListenerOnTutorialDownloaded(OnTutorialDownloaded);
        tutorialPresenter.AddListenerOnTutorialZipLocallyDeleted(OnTutorialZipLocallyDeleted);
        tutorialPresenter.AddListenerOnTutorialScreenshotTaken(OnTutorialScreenshotTaken);
        tutorialPresenter.AddListenerOnSelectedTutorialPreviewPhotoLoaded(OnSelectedTutorialPreviewPhotoLoaded);
        tutorialPresenter.AddListenerOnTutorialScreenshotDeleted(OnTutorialScreenshotDeleted);
        tutorialPresenter.AddListenerOnTutorialTitleChanged(OnTutorialTitleChanged);
        tutorialPresenter.AddListenerOnTutorialDescriptionChanged(OnTutorialDescriptionChanged);
    }

    public override void DisposeListeners()
    {
        base.DisposeListeners();
        tutorialTaskPresenter.RemoveListenerOnAdded(OnTaskAdded);
        tutorialTaskPresenter.RemoveListenerOnRemoved(OnTaskRemoved);
        tutorialPresenter.RemoveListenerOnTutorialSet(OnTutorialSet);
        tutorialPresenter.RemoveListenerOnTutorialSaved(OnTutorialSaved);
        tutorialPresenter.RemoveListenerOnTutorialUploaded(OnTutorialUploaded);
        tutorialPresenter.RemoveListenerOnTutorialPublishedToggled(OnTutorialPublishedToggled);
        tutorialPresenter.RemoveListenerOnTutorialAdded(OnTutorialAdded);
        tutorialPresenter.RemoveListenerOnTutorialUnadded(OnTutorialUnadded);
        tutorialPresenter.RemoveListenerOnTutorialDownloaded(OnTutorialDownloaded);
        tutorialPresenter.RemoveListenerOnTutorialZipLocallyDeleted(OnTutorialZipLocallyDeleted);
        tutorialPresenter.RemoveListenerOnTutorialScreenshotTaken(OnTutorialScreenshotTaken);
        tutorialPresenter.RemoveListenerOnSelectedTutorialPreviewPhotoLoaded(OnSelectedTutorialPreviewPhotoLoaded);
        tutorialPresenter.RemoveListenerOnTutorialScreenshotDeleted(OnTutorialScreenshotDeleted);
        tutorialPresenter.RemoveListenerOnTutorialTitleChanged(OnTutorialTitleChanged);
        tutorialPresenter.RemoveListenerOnTutorialDescriptionChanged(OnTutorialDescriptionChanged);
    }
    public void OnTutorialScreenshotTaken(TutorialScreenshotTakenEventArgs args)
    {
        SetPreviewImage(args.previewImage);
        deleteScreenshotButton.gameObject.SetActive(true);
    }

    public void OnSelectedTutorialPreviewPhotoLoaded(TutorialPreviewPhotoLoadedEventArgs args)
    {
        var selectedTutorial = tutorialPresenter.GetTutorial();;
        if (selectedTutorial != null && selectedTutorial.id == args.tutorialId)
        {
            SetPreviewImage(args.preview);
        }
    }

    void SetPreviewImage(Sprite sprite)
    {
        if (sprite == null)
        {
            return;
        }
        
        if (currentPreviewSprite != null)
        {
            Destroy(currentPreviewSprite.texture);
            Destroy(currentPreviewSprite);
        }

        currentPreviewSprite = sprite;

        tutorialPreviewImage.sprite = currentPreviewSprite;
        tutorialPreviewImageField.sprite = currentPreviewSprite;
    }

    void SetPreviewImage(byte[] imageBytes)
    {
        if (currentPreviewSprite != null)
        {
            Destroy(currentPreviewSprite.texture);
            Destroy(currentPreviewSprite);
            currentPreviewSprite = null;
        }

        tutorialPreviewImage.sprite = defaultPreviewSprite;
        tutorialPreviewImageField.sprite = defaultPreviewSprite;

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
        tutorialPreviewImageField.sprite = currentPreviewSprite;
    }

    public void OnTutorialScreenshotDeleted(EventArgs args)
    {
        SetPreviewImage((byte[])null);
    }

    public void OnTutorialSaved(TutorialSavedEventArgs args)
    {
        var selectedTutorial = args.tutorialDto;
        ReBuildView(new List<IHViewElement>() { IHTutorial.FromDto(selectedTutorial) });
    }

    public void OnTutorialUploaded(TutorialUploadedEventArgs args)
    {
        var selectedTutorial = args.tutorialDto;
        ReBuildView(new List<IHViewElement>() { IHTutorial.FromDto(selectedTutorial) });
    }

    public void OnTaskAdded(TutorialTaskAddedEventArgs args)
    {
        var selectedTutorial = tutorialPresenter.GetTutorial();
        ReBuildView(new List<IHViewElement>() { IHTutorial.FromDto(selectedTutorial) });
    }

    public void OnTutorialDownloaded(EventArgs args)
    {
        var selectedTutorial = tutorialPresenter.GetTutorial();
        ReBuildView(new List<IHViewElement>() { IHTutorial.FromDto(selectedTutorial) });
    }

    public void OnTutorialZipLocallyDeleted(EventArgs args)
    {
        var selectedTutorial = tutorialPresenter.GetTutorial();
        ReBuildView(new List<IHViewElement>() { IHTutorial.FromDto(selectedTutorial) });
    }

    public void OnTutorialAdded(EventArgs args)
    {
        var selectedTutorial = tutorialPresenter.GetTutorial();
        ReBuildView(new List<IHViewElement>() { IHTutorial.FromDto(selectedTutorial) });
    }

    public void OnTutorialUnadded(EventArgs args)
    {
        var selectedTutorial = tutorialPresenter.GetTutorial();
        ReBuildView(new List<IHViewElement>() { IHTutorial.FromDto(selectedTutorial) });
    }

    public void OnTaskRemoved(TutorialTaskRemovedEventArgs args)
    {
        var selectedTutorial = tutorialPresenter.GetTutorial();
        ReBuildView(new List<IHViewElement>() { IHTutorial.FromDto(selectedTutorial) });
    }

    public void OnTutorialSet(TutorialSetEventArgs args)
    {
        var selectedTutorial = args.tutorialDto;
        ReBuildView(new List<IHViewElement>() { IHTutorial.FromDto(selectedTutorial) });
    }

    public void OnTutorialPublishedToggled(TutorialPublishToggledEventArgs args)
    {
        var isPublished = args.IsPublished;
        ChangePublishedSwitch(!isPublished);
    }

    void ChangePublishedSwitch(bool isPrivate, bool useAnimation = true)
    {
        var pos = isPrivate ? 8 : -8;
        tutorialPublishSwitch.transform.DOLocalMoveX(pos, useAnimation ? 0.2f : 0f);
        
        tutorialPublishSwitch.GetComponentInChildren<Image>().color = isPrivate ? Color.white : new Color(0.4f, 0.49f, 0.64f);
    }

    private void BuildEditorView()
    {
        var tutorial = tutorialPresenter.GetTutorial();
        var isPartyLeader = partyPresenter.IsPartyLeader();

        if (tutorial == null)
        {
            Debug.LogError("BuildEditorView: No tutorial loaded.");
            return;
        }
        var previewImageBytes = tutorialPresenter.GetTutorialPreviewImage();
        SetPreviewImage(previewImageBytes);

        tutorialTitleField.text = tutorial.title;
        tutorialDescriptionField.text = tutorial.description;

        DisableButton(saveTutorialButton, tutorialTitleField.text.Length > 0);
        DisableButton(startPlaymodeButton, tutorial.isPlayable);
        DisableButton(editorSaveButton, tutorialTitleField.text.Length > 0 && !tutorial.isFinalized);
        DisableButton(saveAndExitButton, !tutorial.isFinalized);

        goBackButton.gameObject.SetActive(false);
        pageTitle.text = "Edit Tutorial";
        leaderboardViewButton.gameObject.SetActive(false);

        tutorialInfoPanel.SetActive(false);
        tutorialEditPanel.SetActive(true);

        tutorialPreviewImageGameObject.SetActive(true);
        takeScreenshotButton.gameObject.SetActive(true);
        deleteScreenshotButton.gameObject.SetActive(previewImageBytes != null && previewImageBytes.Length > 0);
        setPreviewInfoPanel.SetActive(false);

        addTutorialButton.gameObject.SetActive(false);
        startLobbyButton.gameObject.SetActive(false);
        installTutorialButton.gameObject.SetActive(false);
        uninstallTutorialButton.gameObject.SetActive(false);
        unaddTutorialButton.gameObject.SetActive(false);
        removeButtons.SetActive(false);
        shareManagerViewButton.gameObject.SetActive(false);

        notAddedInfoPanel.SetActive(false);
        notInstalledInfoPanel.SetActive(false);
        installedInfoPanel.SetActive(false);
        createTutorialInfoPanel.SetActive(false);
        editableInfoPanel.SetActive(false);

        localVersionWidget.SetActive(false);
        editLocalVersionWidget.SetActive(false);
        publishWidget.SetActive(false);

        startPlaymodeButton.gameObject.SetActive(isPartyLeader);
        editorSaveButtons.SetActive((tutorial.isOwned || tutorial.hasEditAccess) && isPartyLeader);
        saveTutorialButton.gameObject.SetActive(false);
        exitButton.gameObject.SetActive(true);
        createButton.gameObject.SetActive(false);
    }

    private void BuildMainMenuView(List<IHViewElement> elements)
    {
        IHTutorial selectedTutorial = null;
        if (elements.All(e => e is IHTutorial))
        {
            if (elements.Count != 0)
            {
                selectedTutorial = elements[0] as IHTutorial;
            }
        }
        else
        {
            Debug.LogError($"IHTutorialDetailView csak IHTutorial elemekkel használható! ${elements[0].GetType()}");
        }
        var previewImageBytes = tutorialPresenter.GetTutorialPreviewImage();
        SetPreviewImage(previewImageBytes);

        var isEditing = selectedTutorial?.id != null;

        var currentPlayerId = playerPresenter.GetCurrentPlayer().id;

        var isOwned = selectedTutorial?.isOwned ?? false;
        var hasEditAccess = (selectedTutorial?.hasEditAccess ?? false) || isOwned;
        var isTutorialInstalled = selectedTutorial?.isInstalled ?? false;
        var isTutorialUploaded = selectedTutorial?.isUploaded ?? false;
        var isTutorialAdded = selectedTutorial?.isAdded ?? false;
        var canUpload = !isTutorialUploaded || isEditing && hasEditAccess && isTutorialInstalled && selectedTutorial.localLastModifiedAt != selectedTutorial.serverLastModifiedAt;
        var canUpdateLocal = isEditing && isTutorialInstalled && selectedTutorial.localLastModifiedAt != selectedTutorial.serverLastModifiedAt;

        var dateFormat = "yyyy. MM. dd. HH:mm";

        ChangePublishedSwitch(selectedTutorial?.isPublic == false, false);
        DisableButton(saveTutorialButton, tutorialTitleField.text.Length > 0);
        DisableButton(createButton, tutorialTitleField.text.Length > 0);

        if (!isEditing)
        {
            selectedTutorial = new IHTutorial("", "", false);

            goBackButton.gameObject.SetActive(true);
            pageTitle.text = "Create Tutorial";
            tutorialInfoPanel.SetActive(false);
            tutorialEditPanel.SetActive(true);
            shareManagerViewButton.gameObject.SetActive(false);
            leaderboardViewButton.gameObject.SetActive(false);
            
            tutorialTitleField.text = selectedTutorial.title;
            tutorialDescriptionField.text = selectedTutorial.description;
            tutorialPreviewImageGameObject.SetActive(false);
            setPreviewInfoPanel.SetActive(true);

            addTutorialButton.gameObject.SetActive(false);
            startLobbyButton.gameObject.SetActive(false);
            startPlaymodeButton.gameObject.SetActive(false);
            installTutorialButton.gameObject.SetActive(false);
            uninstallTutorialButton.gameObject.SetActive(false);
            unaddTutorialButton.gameObject.SetActive(false);
            removeButtons.SetActive(false);
            notAddedInfoPanel.SetActive(false);
            notInstalledInfoPanel.SetActive(false);
            installedInfoPanel.SetActive(false);
            createTutorialInfoPanel.SetActive(true);
            editableInfoPanel.SetActive(false);
            editorSaveButtons.SetActive(false);
            saveTutorialButton.gameObject.SetActive(false);
            exitButton.gameObject.SetActive(false);
            createButton.gameObject.SetActive(true);
            publishWidget.SetActive(false);
        } else if (isEditing && hasEditAccess)
        {
            goBackButton.gameObject.SetActive(true);
            pageTitle.text = "Edit Tutorial";
            tutorialInfoPanel.SetActive(false);
            tutorialEditPanel.SetActive(true);
            shareManagerViewButton.gameObject.SetActive(isOwned && isTutorialUploaded);
            if (selectedTutorial.isUploaded)
            {
                leaderboardViewButton.gameObject.SetActive(true);
                leaderboardViewButton.SetparamElements(new List<IHViewElement>() { selectedTutorial });
            }
            else
            {
                leaderboardViewButton.gameObject.SetActive(false);
            }

            tutorialTitleField.text = selectedTutorial.title;
            tutorialDescriptionField.text = selectedTutorial.description;
            tutorialPreviewImageGameObject.SetActive(true);
            deleteScreenshotButton.gameObject.SetActive(false);
            takeScreenshotButton.gameObject.SetActive(false);
            setPreviewInfoPanel.SetActive(false);

            addTutorialButton.gameObject.SetActive(false);
            startLobbyButton.gameObject.SetActive(isTutorialInstalled);
            startPlaymodeButton.gameObject.SetActive(false);
            installTutorialButton.gameObject.SetActive(!isTutorialInstalled && isOwned);
            uninstallTutorialButton.gameObject.SetActive(isTutorialInstalled && isOwned);
            unaddTutorialButton.gameObject.SetActive(false);
            removeButtons.SetActive(!isOwned);
            removeUnaddTutorialButton.gameObject.SetActive(!isOwned);
            removeUninstallTutorialButton.gameObject.SetActive(!isOwned && isTutorialInstalled);
            removeInstallTutorialButton.gameObject.SetActive(!isOwned && !isTutorialInstalled);
            notAddedInfoPanel.SetActive(false);
            notInstalledInfoPanel.SetActive(!isTutorialInstalled);
            installedInfoPanel.SetActive(false);
            createTutorialInfoPanel.SetActive(false);
            editableInfoPanel.SetActive(isTutorialInstalled);
            editTutorialMadeByText.text = selectedTutorial.createdBy.name;
            editTutorialMadeByAvatar.Initialize(selectedTutorial.createdBy);
            editTutorialLastUpdatedAtText.text = selectedTutorial.serverLastModifiedAt == null ? "Not uploaded yet" : selectedTutorial.serverLastModifiedAt?.ToLocalTime().ToString(dateFormat);

            editLocalVersionWidget.SetActive(canUpload);
            editUploadLocalButton.gameObject.SetActive(canUpload);
            editUpdateLocalButton.gameObject.SetActive(canUpdateLocal);
            editTutorialLocalLastUpdatedAtText.text = canUpdateLocal || canUpload ? selectedTutorial.localLastModifiedAt?.ToLocalTime().ToString(dateFormat) : "Not installed yet";
            editTutorialLastUpdatedAtLabel.color = canUpdateLocal ? canUpdateLocalColor : Color.white;
            editTutorialLastUpdatedAtText.color = canUpdateLocal ? canUpdateLocalColor : Color.white;
            editTutorialLocalLastUpdatedAtText.color = canUpload ? canUploadColor : Color.white;
            editTutorialLocalLastUpdatedAtLabel.color = canUpload ? canUploadColor : Color.white;

            saveTutorialButton.gameObject.SetActive(isTutorialInstalled);
            editorSaveButtons.SetActive(false);
            exitButton.gameObject.SetActive(false);
            createButton.gameObject.SetActive(false);
            publishWidget.SetActive(isTutorialUploaded && isOwned);
        } else
        {
            goBackButton.gameObject.SetActive(true);
            pageTitle.text = "Tutorial";
            shareManagerViewButton.gameObject.SetActive(false);
            if (selectedTutorial.isUploaded)
            {
                leaderboardViewButton.gameObject.SetActive(true);
                leaderboardViewButton.SetparamElements(new List<IHViewElement>() { selectedTutorial });
            }
            else
            {
                leaderboardViewButton.gameObject.SetActive(false);
            }

            tutorialInfoPanel.SetActive(true);
            tutorialEditPanel.SetActive(false);

            tutorialTitleText.text = selectedTutorial.title;
            tutorialDescriptionText.text = selectedTutorial.description;
            tutorialMadeByText.text = selectedTutorial.createdBy?.name ?? "";
            tutorialMadeByAvatar.Initialize(selectedTutorial.createdBy);

            tutorialLastUpdatedAtText.text = selectedTutorial.serverLastModifiedAt?.ToLocalTime().ToString(dateFormat) ?? "";

            tutorialPreviewImageGameObject.SetActive(false);
            setPreviewInfoPanel.SetActive(false);
            createTutorialInfoPanel.SetActive(false);
            editableInfoPanel.SetActive(false);

            saveTutorialButton.gameObject.SetActive(false);
            editorSaveButtons.SetActive(false);
            exitButton.gameObject.SetActive(false);
            createButton.gameObject.SetActive(false);
            publishWidget.SetActive(false);

            if (!isTutorialAdded)
            {
                addTutorialButton.gameObject.SetActive(true);

                startLobbyButton.gameObject.SetActive(false);
                startPlaymodeButton.gameObject.SetActive(false);

                installTutorialButton.gameObject.SetActive(false);
                uninstallTutorialButton.gameObject.SetActive(false);
                unaddTutorialButton.gameObject.SetActive(false);

                removeButtons.SetActive(false);

                notAddedInfoPanel.SetActive(true);
                notInstalledInfoPanel.SetActive(false);
                installedInfoPanel.SetActive(false);

                localVersionWidget.SetActive(false);
                updateLocalButton.gameObject.SetActive(false);
            }
            else if (!isTutorialInstalled)
            {
                addTutorialButton.gameObject.SetActive(false);

                startLobbyButton.gameObject.SetActive(false);
                startPlaymodeButton.gameObject.SetActive(false);

                installTutorialButton.gameObject.SetActive(true);
                uninstallTutorialButton.gameObject.SetActive(false);

                unaddTutorialButton.gameObject.SetActive(true);

                removeButtons.SetActive(false);

                notAddedInfoPanel.SetActive(false);
                notInstalledInfoPanel.SetActive(true);
                installedInfoPanel.SetActive(false);

                localVersionWidget.SetActive(false);
                updateLocalButton.gameObject.SetActive(false);
            }
            else
            {
                addTutorialButton.gameObject.SetActive(false);

                startLobbyButton.gameObject.SetActive(true);
                startPlaymodeButton.gameObject.SetActive(false);

                installTutorialButton.gameObject.SetActive(false);

                removeButtons.SetActive(true);
                removeUnaddTutorialButton.gameObject.SetActive(true);
                removeUninstallTutorialButton.gameObject.SetActive(true);
                removeInstallTutorialButton.gameObject.SetActive(false);

                unaddTutorialButton.gameObject.SetActive(false);
                uninstallTutorialButton.gameObject.SetActive(false);

                notAddedInfoPanel.SetActive(false);
                notInstalledInfoPanel.SetActive(false);
                installedInfoPanel.SetActive(true);

                localVersionWidget.SetActive(canUpdateLocal);
                updateLocalButton.gameObject.SetActive(canUpdateLocal);

                if (canUpdateLocal)
                {
                    tutorialLocalLastUpdatedAtText.text =
                        selectedTutorial.localLastModifiedAt?.ToLocalTime().ToString(dateFormat);
                }
            }
        }
        tutorialPresenter.SetTutorial(TutorialDto.FromView(selectedTutorial));
    }

    private void DisableButton(Button button, bool enabled)
    {
        var newColor = enabled ? Color.white : new Color(0.65f, 0.65f, 0.65f);
        button.enabled = enabled;
        var colors = button.colors;
        colors.normalColor = newColor;
        button.colors = colors;

        newColor = enabled ? Color.white : new Color(0.85f, 0.85f, 0.85f);
        button.GetComponentInChildren<TextMeshProUGUI>().color = newColor;
        var icon = button.GetComponentsInChildren<Image>().FirstOrDefault(t => t.name == "Icon");
        if (icon != null)
        {
            icon.color = newColor;
        }
    }

    private void ToggleTutorialPublished()
    {
        var selectedTutorial = tutorialPresenter.GetTutorial();
        tutorialPresenter.ToggleTutorialPublished(selectedTutorial.id);
    }

    private void UploadTutorial()
    {
        tutorialPresenter.UploadTutorial();
    }

    private void UpdateTutorial()
    {
        InstallTutorial();
    }

    private void Create()
    {
        var currentPlayer = playerPresenter.GetCurrentPlayer();
        var tutorial = new TutorialDto(
            tutorialTitleField.text,
            tutorialDescriptionField.text,
            MongoIdGenerator.Generate(),
            DateTime.Now,
            null,
            new Vector3Data(new Vector3(0, 0, 0)),
            false,
            currentPlayer.ToData(),
            true,
            true,
            false,
            true,
            false,
            false,
            false,
            false
        );

        tutorialPresenter.SetTutorial(tutorial);
        Save();
    }

    private void Save()
    {
        var currentTutorial = tutorialPresenter.GetTutorial();
        var tutorial = new TutorialDto(currentTutorial, tutorialTitleField.text, tutorialDescriptionField.text);

        tutorialPresenter.SetTutorial(tutorial);
        tutorialPresenter.SaveTutorialRequested();
    }

    private void Exit()
    {
        ObjectManager.Instance.ClearAllObjects();
        PartyLeaveManager.Leave();
    }

    private void SaveAndExit()
    {
        Save();
        Exit();
    }

    private void StartLobby()
    {
        var manager = NetworkManager.singleton;
        manager.StartHost();
    }

    private void StartPlayMode()
    {
        Save();
        tutorialPresenter.StartTutorialPlayMode();
    }

    private void TakeScreenshot()
    {
        tutorialPresenter.TakeTutorialScreenshot(Camera.main);
    }

    private void DeleteScreenshot()
    {
        tutorialNetworkSync.CmdDeleteScreenshot();
    }

    private void AddTutorial()
    {
        var selectedTutorial = tutorialPresenter.GetTutorial();
        tutorialPresenter.AddTutorialToLibrary(selectedTutorial.id);
    }

    private void UnAddTutorial()
    {
        var selectedTutorial = tutorialPresenter.GetTutorial();
        tutorialPresenter.UnaddTutorialFromLibrary(selectedTutorial.id);
    }

    private void InstallTutorial()
    {
        var selectedTutorial = tutorialPresenter.GetTutorial();
        tutorialPresenter.DownloadTutorial(selectedTutorial.id);
    }

    private void UnInstallTutorial()
    {
        var selectedTutorial = tutorialPresenter.GetTutorial();
        tutorialPresenter.DeleteTutorialLocally(selectedTutorial.id);
    }

    private void ChangeTutorialTitle(string value)
    {
        DisableButton(createButton, value.Length > 0);
        DisableButton(saveTutorialButton, value.Length > 0);
        DisableButton(editorSaveButton, value.Length > 0);
        DisableButton(saveAndExitButton, value.Length > 0);
        DisableButton(startPlaymodeButton, value.Length > 0);
        
        if (tutorialNetworkSync != null)
        {
            tutorialNetworkSync.CmdSetTutorialTitle(value);
        }
    }

    private void ChangeTutorialDescription(string value)
    {
        if (tutorialNetworkSync != null)
        {
            tutorialNetworkSync.CmdSetTutorialDescription(value);
        }
    }

    void OnTutorialTitleChanged(string args)
    {
        DisableButton(createButton, args.Length > 0);
        DisableButton(saveTutorialButton, args.Length > 0);
        DisableButton(editorSaveButton, args.Length > 0);
        DisableButton(saveAndExitButton, args.Length > 0);
        DisableButton(startPlaymodeButton, args.Length > 0);

        tutorialTitleField.text = args;
    }

    void OnTutorialDescriptionChanged(string args)
    {
        tutorialDescriptionField.text = args;
    }

    public bool IsInTutorialEditor()
    {
        return tutorialPresenter.GetTutorialMode() == TutorialMode.Editor;

    }

    public bool IsInPlayMode()
    {
        return tutorialPresenter.GetTutorialMode() == TutorialMode.Play;
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
        BuildView(elements);
    }
}
