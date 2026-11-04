using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHCustomObjectEditorGrid : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] Image image;
    [SerializeField] IHListView presetButtonsListView;
    [SerializeField] Button spawnDefaultSizeButton;

    IHCustomObject customObject;

    public CustomObjectPresenter customObjectPresenter
    {
        get
        {
            return AppInit.Instance.CustomObjectPresenter;
        }
    }

    void Awake()
    {
        spawnDefaultSizeButton.onClick.AddListener(SpawnPresetSizedObject);
    }

    private void SpawnPresetSizedObject()
    {
        TestPlayer.LocalPlayer.CreateCustomObject(
            customObject.name,
            customObject.scale,
            customObject._id
        );
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHCustomObject customObject)
        {
            BuildRow(customObject);
        }
        else
        {
            Debug.LogError("IHCustomObjectEditorGrid csak IHCustomObject elemekkel használható!");
        }
    }

    public async override Task<List<IHViewElement>> GetElements()
    {
        var customObjects = await customObjectPresenter.ListCustomObjectsForEditor();

        return customObjects.Select(customObject => IHCustomObject.FromListDto(customObject) as IHViewElement).ToList();
    }

    private void BuildRow(IHCustomObject customObject)
    {
        this.customObject = customObject;

        title.text = customObject.name;

        BuildPresetButtons();
    }

    private void BuildPresetButtons()
    {
        var elements = customObject.scalePresets?
            .Take(3)
            .Select((scale, index) => new IHCustomObjectSizePreset
            {
                index = index,
                customObject = customObject,
                scale = scale
            } as IHViewElement)
            .ToList() ?? new List<IHViewElement>();

        presetButtonsListView.BuildView(elements);
    }

    public override void RowsLoaded(List<IHViewElement> elements)
    {
        var customObjectDtos = elements
            .OfType<IHCustomObject>()
            .Select(customObject => IHCustomObject.ToListDto(customObject))
            .ToList();

        _ = customObjectPresenter.LoadCustomObjectPreviewPhotos(customObjectDtos);
    }

    public override void InitListeners()
    {
        customObjectPresenter.AddListenerOnCustomObjectPreviewLoaded(
            OnCustomObjectPreviewPhotoLoaded
        );
    }

    public override void DisposeListeners()
    {
        customObjectPresenter.RemoveListenerOnCustomObjectPreviewLoaded(
            OnCustomObjectPreviewPhotoLoaded
        );
    }

    private void OnCustomObjectPreviewPhotoLoaded(CustomObjectPreviewPhotoLoadedEventArgs args)
    {
        if (this == null || customObject == null)
            return;

        if (args.customObjectId != customObject._id)
            return;

        if (image == null || args.preview == null)
            return;

        image.sprite = args.preview;
    }
}