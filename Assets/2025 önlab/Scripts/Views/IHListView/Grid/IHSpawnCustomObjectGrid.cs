using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHSpawnCustomObjectGrid : IHListViewRow
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] Image image;
    [SerializeField] Button spawnObjectButton;
    private string customObjectId;
    public CustomObjectPresenter customObjectPresenter
    {
        get
        {
            return AppInit.Instance.CustomObjectPresenter;
        }
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHCustomObject customObject)
        {
            BuildRow(customObject);
        }
        else
        {
            Debug.LogError("IHCustomObjectGrid csak IHCustomObject elemekkel használható!");
        }
    }

    public override async Task<List<IHViewElement>> GetElements()
    {
        List<CustomObjectListItemDto> customObjects = await customObjectPresenter.ListCustomObjects();
        return customObjects.Select((step) => IHCustomObject.FromListDto(step) as IHViewElement).ToList();
    }

    public override void RowsLoaded(List<IHViewElement> elements)
    {
        var customObjectDtos = elements.OfType<IHCustomObject>().Select((t) => CustomObjectListItemDto.FromView(t)).ToList();

        customObjectPresenter.LoadCustomObjectPreviewPhotos(customObjectDtos);
    }

    private void BuildRow(IHCustomObject customObject)
    {
        title.text = customObject.name;
        customObjectId = customObject._id;

        spawnObjectButton.onClick.AddListener(() => TestPlayer.LocalPlayer.CreateCustomObject(customObject.name, customObject.scale, customObject._id));
    }

    public override void InitListeners() {
        customObjectPresenter.AddListenerOnCustomObjectPreviewLoaded(OnCustomObjectPreviewLoaded);
    }

    public override void DisposeListeners() {
        customObjectPresenter.RemoveListenerOnCustomObjectPreviewLoaded(OnCustomObjectPreviewLoaded);
    }

    public void OnCustomObjectPreviewLoaded(CustomObjectPreviewPhotoLoadedEventArgs args)
    {
        if (this == null)
        {
            return;
        }

        if (args.customObjectId != customObjectId)
            return;

        if (image == null)
            return;

        image.sprite = args.preview;
    }
}
