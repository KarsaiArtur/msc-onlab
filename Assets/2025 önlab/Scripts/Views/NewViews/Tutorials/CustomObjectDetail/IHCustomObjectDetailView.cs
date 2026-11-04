
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHCustomObjectDetailView : InfoHubView
{
    /// Details
    [SerializeField] SwitchViewButton shareManagerViewButton;
    [SerializeField] SwitchViewButton goBackButton;
    [SerializeField] TextMeshProUGUI pageTitle;
    [SerializeField] TextMeshProUGUI customObjectNameText;
    [SerializeField] Image customObjectPreviewImage;
    [SerializeField] TextMeshProUGUI tutorialMadeByText;
    [SerializeField] IHAvatarWidget tutorialMadeByAvatar;

    /// Editing
    [SerializeField] TMP_InputField customObjectNameField;
    [SerializeField] GameObject customObjectPreviewImageGameObject;
    [SerializeField] Image customObjectPreviewImageField;

    /// Actions
    [SerializeField] Button addCustomObjectButton;
    [SerializeField] Button editDefaulSizeButton;
    [SerializeField] Button unaddCustomObjectButton;
    [SerializeField] GameObject notAddedInfoPanel;
    [SerializeField] GameObject editableInfoPanel;
    [SerializeField] TextMeshProUGUI editTutorialMadeByText;
    [SerializeField] IHAvatarWidget editTutorialMadeByAvatar;
    [SerializeField] Button saveCustomObjectButton;
    [SerializeField] GameObject editorSaveButtons;
    [SerializeField] Button editorSaveButton;
    [SerializeField] Button saveAndExitButton;
    [SerializeField] Button exitButton;
    [SerializeField] GameObject customObjectInfoPanel;
    [SerializeField] GameObject customObjectEditPanel;
    [SerializeField] GameObject customObjectPublishSwitch;
    [SerializeField] Button customObjectPublishSwitchButton;
    [SerializeField] GameObject publishWidget;
    [SerializeField] Sprite defaultPreviewSprite;

    /// Size Presets
    [SerializeField] GameObject sizePresetsListContainer;
    [SerializeField] IHListView sizePresetsListView;
    [SerializeField] Button addSizePresetButton;

    /// Scale Editor
    [SerializeField] GameObject proportionalScaleSwitch;
    [SerializeField] Button proportionalScaleSwitchButton;
    [SerializeField] GameObject proportionalScaleWidget;

    /// Scale Information
    [SerializeField] GameObject scaleEditorInfoPanel;
    [SerializeField] TextMeshProUGUI scaleEditorTitleText;
    [SerializeField] TextMeshProUGUI scaleEditorXText;
    [SerializeField] TextMeshProUGUI scaleEditorYText;
    [SerializeField] TextMeshProUGUI scaleEditorZText;
    [SerializeField] GameObject defaultScaleInfoPanel;
    [SerializeField] TextMeshProUGUI defaultScaleXText;
    [SerializeField] TextMeshProUGUI defaultScaleYText;
    [SerializeField] TextMeshProUGUI defaultScaleZText;

    private Sprite currentPreviewSprite;
    private bool isSavingScale;

    public CustomObjectPresenter customObjectPresenter =>
        AppInit.Instance.CustomObjectPresenter;

    public CustomObjectEditorManager editorManager =>
        CustomObjectEditorManager.Instance;

    private void Awake()
    {
        addCustomObjectButton.onClick.AddListener(AddCustomObject);
        unaddCustomObjectButton.onClick.AddListener(UnaddCustomObject);
        customObjectPublishSwitchButton.onClick.AddListener(ToggleCustomObjectPublished);
        addSizePresetButton.onClick.AddListener(AddSizePreset);
        editDefaulSizeButton.onClick.AddListener(EditDefaultSize);

        proportionalScaleSwitchButton.onClick.AddListener(ToggleProportionalScale);
        editorSaveButton.onClick.AddListener(SaveEditedScale);
        saveAndExitButton.onClick.AddListener(SaveAndExitEditor);
        exitButton.onClick.AddListener(ExitEditor);
    }

    private void Update()
    {
        if (customObjectPresenter.GetScaleEditMode() ==
            CustomObjectScaleEditMode.None)
        {
            return;
        }

        UpdateScaleEditorValues();
    }

    public override void BuildView(List<IHViewElement> elements)
    {
        if (customObjectPresenter.GetScaleEditMode() !=
            CustomObjectScaleEditMode.None)
        {
            BuildCustomObjectEditorView();
            return;
        }

        if (elements == null ||
            elements.Count == 0 ||
            elements[0] is not IHCustomObject selectedCustomObject)
        {
            Debug.LogError(
                "IHCustomObjectDetailView csak IHCustomObject elemekkel használható!"
            );
            return;
        }

        customObjectPresenter.SetCustomObject(
            IHCustomObject.ToListDto(selectedCustomObject)
        );

        editorManager.SetCustomObject(selectedCustomObject);

        BuildMainMenuView();
    }

    private void BuildMainMenuView()
    {
        var customObject = customObjectPresenter.GetCustomObject();

        if (customObject == null)
        {
            Debug.LogError("BuildMainMenuView: No custom object selected.");
            return;
        }

        var isOwned = customObject.isOwned;
        var isAdded = customObject.isAdded;
        var hasAccess = isOwned || isAdded;
        var hasEditAccess = customObject.hasEditAccess || isOwned;

        pageTitle.text = isOwned ? "My Custom Object" : "Custom Object";

        goBackButton.gameObject.SetActive(true);

        customObjectNameText.text = customObject.name;
        customObjectNameField.SetTextWithoutNotify(customObject.name);

        tutorialMadeByText.text = customObject.createdBy?.name ?? "";
        editTutorialMadeByText.text = customObject.createdBy?.name ?? "";

        if (customObject.createdBy != null)
        {
            tutorialMadeByAvatar.Initialize(customObject.createdBy);
            editTutorialMadeByAvatar.Initialize(customObject.createdBy);
        }

        SetPreviewImage(customObjectPresenter.GetCustomObjectPreviewImage());

        customObjectInfoPanel.SetActive(!hasEditAccess);
        customObjectEditPanel.SetActive(hasEditAccess);
        customObjectPreviewImageGameObject.SetActive(hasEditAccess);
        editableInfoPanel.SetActive(hasEditAccess);

        addCustomObjectButton.gameObject.SetActive(!hasAccess);
        unaddCustomObjectButton.gameObject.SetActive(isAdded && !isOwned);
        notAddedInfoPanel.SetActive(!hasAccess);

        shareManagerViewButton.gameObject.SetActive(isOwned);
        editDefaulSizeButton.gameObject.SetActive(hasEditAccess);
        saveCustomObjectButton.gameObject.SetActive(hasEditAccess);

        editorSaveButtons.SetActive(false);
        editorSaveButton.gameObject.SetActive(false);
        saveAndExitButton.gameObject.SetActive(false);
        exitButton.gameObject.SetActive(false);

        proportionalScaleWidget.SetActive(false);
        scaleEditorInfoPanel.SetActive(false);

        publishWidget.SetActive(isOwned);
        ChangePublishedSwitch(!customObject.isPublic, false);

        RefreshSizePresetsVisibility();
        BuildSizePresetsList();

        var defaultScale = customObject?.scale;
        defaultScaleInfoPanel.SetActive(defaultScale != null);
        defaultScaleXText.text = defaultScale != null ? $"{defaultScale.x:0.##}" : "—";
        defaultScaleYText.text = defaultScale != null ? $"{defaultScale.y:0.##}" : "—";
        defaultScaleZText.text = defaultScale != null ? $"{defaultScale.z:0.##}" : "—";
    }

    private void BuildCustomObjectEditorView()
    {
        var customObject = customObjectPresenter.GetCustomObject();

        if (customObject == null)
        {
            Debug.LogError(
                "BuildCustomObjectEditorView: No custom object selected."
            );
            return;
        }

        var mode = customObjectPresenter.GetScaleEditMode();
        var presetIndex = customObjectPresenter.GetScaleEditPresetIndex();

        pageTitle.text = mode == CustomObjectScaleEditMode.Default
            ? "Editing Default Size"
            : $"Editing Preset {(char)('A' + presetIndex)}";
            
        if (customObject.createdBy != null)
        {
            tutorialMadeByAvatar.Initialize(customObject.createdBy);
            editTutorialMadeByAvatar.Initialize(customObject.createdBy);
        }

        customObjectNameText.text = customObject.name;

        goBackButton.gameObject.SetActive(false);
        addCustomObjectButton.gameObject.SetActive(false);
        unaddCustomObjectButton.gameObject.SetActive(false);
        editDefaulSizeButton.gameObject.SetActive(false);
        notAddedInfoPanel.SetActive(false);

        customObjectInfoPanel.SetActive(true);
        customObjectEditPanel.SetActive(false);
        customObjectPreviewImageGameObject.SetActive(false);
        editableInfoPanel.SetActive(false);

        shareManagerViewButton.gameObject.SetActive(false);
        publishWidget.SetActive(false);
        saveCustomObjectButton.gameObject.SetActive(false);

        defaultScaleInfoPanel.gameObject.SetActive(false);
        sizePresetsListContainer.SetActive(false);
        addSizePresetButton.gameObject.SetActive(false);

        editorSaveButtons.SetActive(true);
        editorSaveButton.gameObject.SetActive(true);
        saveAndExitButton.gameObject.SetActive(true);
        exitButton.gameObject.SetActive(true);

        proportionalScaleWidget.SetActive(true);
        scaleEditorInfoPanel.SetActive(true);

        SetProportionalScale(
            customObjectPresenter.GetProportionalScale(),
            false
        );

        switch (mode)
        {
            case CustomObjectScaleEditMode.Default:
                scaleEditorTitleText.text = "Editing Default Size";
                break;

            case CustomObjectScaleEditMode.Preset:
                scaleEditorTitleText.text =
                    $"Editing Preset {(char)('A' + presetIndex)}";
                break;

            default:
                scaleEditorTitleText.text = "Editing Size";
                break;
        }

        UpdateScaleEditorValues();
    }

    private void UpdateScaleEditorValues()
    {
        if (editorManager == null)
        {
            SetScaleTextValues(null);
            return;
        }

        SetScaleTextValues(editorManager.GetCurrentScale());
    }

    private void SetScaleTextValues(Vector3Data scale)
    {
        if (scale == null)
        {
            scaleEditorXText.text = "—";
            scaleEditorYText.text = "—";
            scaleEditorZText.text = "—";
            return;
        }

        scaleEditorXText.text = $"{scale.x:0.##}";
        scaleEditorYText.text = $"{scale.y:0.##}";
        scaleEditorZText.text = $"{scale.z:0.##}";
    }

    private void BuildSizePresetsList()
    {
        var customObject = customObjectPresenter.GetCustomObject();

        var elements = customObject?.scalePresets?
            .Take(3)
            .Select((scale, index) => new IHCustomObjectSizePreset
            {
                index = index,
                scale = scale
            } as IHViewElement)
            .ToList() ?? new List<IHViewElement>();

        sizePresetsListView.BuildView(elements);

        addSizePresetButton.transform.SetAsLastSibling();
    }

    private void RefreshSizePresetsVisibility()
    {
        var customObject = customObjectPresenter.GetCustomObject();

        if (customObject == null)
        {
            sizePresetsListContainer.SetActive(false);
            addSizePresetButton.gameObject.SetActive(false);
            return;
        }

        var hasAccess = customObject.isOwned || customObject.isAdded;
        var presetCount = customObject.scalePresets?.Count ?? 0;

        sizePresetsListContainer.SetActive(hasAccess);
        addSizePresetButton.gameObject.SetActive(
            hasAccess && presetCount < 3
        );
    }

    private void SetPreviewImage(Sprite sprite)
    {
        currentPreviewSprite = sprite != null
            ? sprite
            : defaultPreviewSprite;

        customObjectPreviewImage.sprite = currentPreviewSprite;
        customObjectPreviewImageField.sprite = currentPreviewSprite;

        customObjectPreviewImage.preserveAspect = true;
        customObjectPreviewImageField.preserveAspect = true;
    }

    public void OnSelectedCustomObjectPreviewLoaded(
        CustomObjectPreviewPhotoLoadedEventArgs args)
    {
        var customObject = customObjectPresenter.GetCustomObject();

        if (customObject == null ||
            customObject._id != args.customObjectId)
        {
            return;
        }

        SetPreviewImage(args.preview);
    }

    private void ChangePublishedSwitch(
        bool isPrivate,
        bool useAnimation = true)
    {
        var pos = isPrivate ? 8 : -8;

        customObjectPublishSwitch.transform.DOLocalMoveX(
            pos,
            useAnimation ? 0.2f : 0f
        );

        customObjectPublishSwitch.GetComponentInChildren<Image>().color =
            isPrivate
                ? Color.white
                : new Color(0.4f, 0.49f, 0.64f);
    }

    private void EditDefaultSize()
    {
        try
        {
            customObjectPresenter.StartEditDefaultSize();
            editorManager.OpenEditor();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to start default size editor: {ex}");
        }
    }

    private void ToggleProportionalScale()
    {
        if (customObjectPresenter.GetScaleEditMode() ==
            CustomObjectScaleEditMode.None)
        {
            return;
        }

        var proportionalScale =
            customObjectPresenter.ToggleProportionalScale();

        editorManager.ApplyProportionalScale();

        SetProportionalScale(proportionalScale, true);
        UpdateScaleEditorValues();
    }

    private void SetProportionalScale(
        bool proportionalScale,
        bool animate)
    {
        var pos = proportionalScale ? 8 : -8;

        proportionalScaleSwitch.transform.DOLocalMoveX(
            pos,
            animate ? 0.2f : 0f
        );

        proportionalScaleSwitch.GetComponentInChildren<Image>().color =
            proportionalScale
                ? Color.white
                : new Color(0.4f, 0.49f, 0.64f);
    }

    private void SaveEditedScale()
    {
        _ = SaveScaleAsync(false);
    }

    private void SaveAndExitEditor()
    {
        _ = SaveScaleAsync(true);
    }

    private async Task SaveScaleAsync(bool exitAfterSave)
    {
        if (isSavingScale ||
            editorManager == null ||
            editorManager.IsLoading ||
            editorManager.IsSaving)
        {
            return;
        }

        isSavingScale = true;

        editorSaveButton.interactable = false;
        saveAndExitButton.interactable = false;
        exitButton.interactable = false;

        var saved = false;

        try
        {
            await editorManager.Save();
            saved = true;
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to save custom object scale: {ex}");
        }
        finally
        {
            isSavingScale = false;

            if (this != null)
            {
                editorSaveButton.interactable = true;
                saveAndExitButton.interactable = true;
                exitButton.interactable = true;
            }
        }

        if (saved && exitAfterSave && this != null)
        {
            ExitEditor();
        }
    }

    private void ExitEditor()
    {
        if (isSavingScale || editorManager == null)
            return;

        editorManager.ExitCustomObjectEditor();
    }

    private void ToggleCustomObjectPublished()
    {
        var customObject = customObjectPresenter.GetCustomObject();

        if (customObject == null || !customObject.isOwned)
            return;

        _ = ToggleCustomObjectPublishedAsync(customObject._id);
    }

    private async Task ToggleCustomObjectPublishedAsync(
        string customObjectId)
    {
        try
        {
            await customObjectPresenter.ToggleCustomObjectPublished(
                customObjectId
            );
        }
        catch (Exception ex)
        {
            Debug.LogError(
                $"Failed to toggle custom object published: {ex}"
            );
        }
    }

    public void OnCustomObjectPublishedToggled(
        CustomObjectPublishedToggledEventArgs args)
    {
        ChangePublishedSwitch(!args.IsPublished);
    }

    private void AddCustomObject()
    {
        var customObject = customObjectPresenter.GetCustomObject();

        if (customObject == null)
            return;

        _ = AddCustomObjectAsync(customObject._id);
    }

    private async Task AddCustomObjectAsync(string customObjectId)
    {
        try
        {
            await customObjectPresenter.AddCustomObjectToLibrary(
                customObjectId
            );
        }
        catch (Exception ex)
        {
            Debug.LogError(
                $"Failed to add custom object to library: {ex}"
            );
        }
    }

    private void UnaddCustomObject()
    {
        var customObject = customObjectPresenter.GetCustomObject();

        if (customObject == null)
            return;

        _ = UnaddCustomObjectAsync(customObject._id);
    }

    private async Task UnaddCustomObjectAsync(string customObjectId)
    {
        try
        {
            await customObjectPresenter.UnaddCustomObjectFromLibrary(
                customObjectId
            );
        }
        catch (Exception ex)
        {
            Debug.LogError(
                $"Failed to unadd custom object from library: {ex}"
            );
        }
    }

    private void AddSizePreset()
    {
        var customObject = customObjectPresenter.GetCustomObject();

        if (customObject == null)
            return;

        var presetCount = customObject.scalePresets?.Count ?? 0;

        if (presetCount >= 3)
            return;

        var scale = customObject.scale;

        if (scale == null)
        {
            Debug.LogWarning(
                "Custom object has no default scale."
            );
            return;
        }

        _ = AddSizePresetAsync(customObject._id, scale);
    }

    private async Task AddSizePresetAsync(
        string customObjectId,
        Vector3Data scale)
    {
        try
        {
            await customObjectPresenter.AddCustomObjectScalePreset(
                customObjectId,
                scale
            );
        }
        catch (Exception ex)
        {
            Debug.LogError(
                $"Failed to add custom object size preset: {ex}"
            );
        }
    }

    public void OnCustomObjectAdded(EventArgs args)
    {
        if (customObjectPresenter.GetScaleEditMode() ==
            CustomObjectScaleEditMode.None)
        {
            BuildMainMenuView();
        }
    }

    public void OnCustomObjectUnadded(EventArgs args)
    {
        if (customObjectPresenter.GetScaleEditMode() ==
            CustomObjectScaleEditMode.None)
        {
            BuildMainMenuView();
        }
    }

    public void OnCustomObjectScaleEdited(EventArgs args)
    {
        if (customObjectPresenter.GetScaleEditMode() ==
            CustomObjectScaleEditMode.None)
        {
            BuildMainMenuView();
        }
    }

    public void OnCustomObjectScalePresetsUpdated(EventArgs args)
    {
        if (customObjectPresenter.GetScaleEditMode() !=
            CustomObjectScaleEditMode.None)
        {
            return;
        }

        RefreshSizePresetsVisibility();
        BuildSizePresetsList();
    }

    public override void InitListeners(InfoHub infoHub)
    {
        base.InitListeners(infoHub);

        sizePresetsListView.InitListeners(infoHub);

        customObjectPresenter.AddListenerOnCustomObjectScaleEdited(
            OnCustomObjectScaleEdited
        );

        customObjectPresenter.AddListenerOnCustomObjectPublishedToggled(
            OnCustomObjectPublishedToggled
        );

        customObjectPresenter.AddListenerOnCustomObjectAdded(
            OnCustomObjectAdded
        );

        customObjectPresenter.AddListenerOnCustomObjectUnadded(
            OnCustomObjectUnadded
        );

        customObjectPresenter.AddListenerOnCustomObjectScalePresetsUpdated(
            OnCustomObjectScalePresetsUpdated
        );

        customObjectPresenter.AddListenerOnSelectedCustomObjectPreviewLoaded(
            OnSelectedCustomObjectPreviewLoaded
        );
    }

    public override void DisposeListeners()
    {
        sizePresetsListView.DisposeListeners();

        customObjectPresenter.RemoveListenerOnCustomObjectScaleEdited(
            OnCustomObjectScaleEdited
        );

        customObjectPresenter.RemoveListenerOnCustomObjectPublishedToggled(
            OnCustomObjectPublishedToggled
        );

        customObjectPresenter.RemoveListenerOnCustomObjectAdded(
            OnCustomObjectAdded
        );

        customObjectPresenter.RemoveListenerOnCustomObjectUnadded(
            OnCustomObjectUnadded
        );

        customObjectPresenter.RemoveListenerOnCustomObjectScalePresetsUpdated(
            OnCustomObjectScalePresetsUpdated
        );

        customObjectPresenter.RemoveListenerOnSelectedCustomObjectPreviewLoaded(
            OnSelectedCustomObjectPreviewLoaded
        );

        base.DisposeListeners();
    }

    public override void DestroyView()
    {
        sizePresetsListView.DestroyView();
        base.DestroyView();
    }

    public override void ReBuildView(List<IHViewElement> elements)
    {
        BuildView(elements);
    }

    private void OnDestroy()
    {
        addCustomObjectButton.onClick.RemoveListener(AddCustomObject);
        unaddCustomObjectButton.onClick.RemoveListener(UnaddCustomObject);
        customObjectPublishSwitchButton.onClick.RemoveListener(ToggleCustomObjectPublished);
        addSizePresetButton.onClick.RemoveListener(AddSizePreset);
        editDefaulSizeButton.onClick.RemoveListener(EditDefaultSize);

        proportionalScaleSwitchButton.onClick.RemoveListener(ToggleProportionalScale);
        editorSaveButton.onClick.RemoveListener(SaveEditedScale);
        saveAndExitButton.onClick.RemoveListener(SaveAndExitEditor);
        exitButton.onClick.RemoveListener(ExitEditor);
    }
}
