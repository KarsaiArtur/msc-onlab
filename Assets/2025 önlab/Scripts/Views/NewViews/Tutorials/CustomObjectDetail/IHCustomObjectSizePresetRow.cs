
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHCustomObjectSizePresetRow : IHListViewRow
{
    [SerializeField] TextMeshProUGUI presetNameText;
    [SerializeField] TextMeshProUGUI presetScaleText;
    [SerializeField] Button editPresetButton;
    [SerializeField] Button deletePresetButton;

    IHCustomObjectSizePreset preset;

    public CustomObjectPresenter customObjectPresenter
    {
        get
        {
            return AppInit.Instance.CustomObjectPresenter;
        }
    }

    void Awake()
    {
        editPresetButton.onClick.AddListener(EditPreset);
        deletePresetButton.onClick.AddListener(DeletePreset);
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHCustomObjectSizePreset preset)
        {
            BuildRow(preset);
        }
        else
        {
            Debug.LogError("IHCustomObjectSizePresetRow csak IHCustomObjectSizePreset elemekkel használható!");
        }
    }

    private void BuildRow(IHCustomObjectSizePreset preset)
    {
        this.preset = preset;
        presetNameText.text = preset.name;

        if (presetScaleText != null)
        {
            presetScaleText.text = $"{preset.scale.x:0.##} × {preset.scale.y:0.##} × {preset.scale.z:0.##}";
        }
    }

    public override Task<List<IHViewElement>> GetElements()
    {
        var customObject = customObjectPresenter.GetCustomObject();

        var presets = customObject?.scalePresets?
            .Take(3)
            .Select((scale, index) => new IHCustomObjectSizePreset
            {
                index = index,
                scale = scale
            } as IHViewElement)
            .ToList() ?? new List<IHViewElement>();

        return Task.FromResult(presets);
    }

    private void EditPreset()
    {
        if (preset == null)
            return;

        customObjectPresenter.StartEditPreset(preset.index);
        CustomObjectEditorManager.Instance.OpenEditor();
    }

    private async void DeletePreset()
    {
        if (preset == null)
            return;

        var customObject = customObjectPresenter.GetCustomObject();

        if (customObject == null)
            return;

        try
        {
            await customObjectPresenter.DeleteCustomObjectScalePreset(
                customObject._id,
                preset.index
            );
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to delete custom object size preset: {ex}");
        }
    }

    void OnDestroy()
    {
        editPresetButton.onClick.RemoveListener(EditPreset);
        deletePresetButton.onClick.RemoveListener(DeletePreset);
    }
}
