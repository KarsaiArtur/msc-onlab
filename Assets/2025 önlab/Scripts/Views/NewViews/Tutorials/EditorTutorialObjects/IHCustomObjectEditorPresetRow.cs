using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IHCustomObjectEditorPresetRow : IHListViewRow
{
    [SerializeField] Button presetButton;
    [SerializeField] TextMeshProUGUI presetButtonText;

    private IHCustomObjectSizePreset preset;

    void Awake()
    {
        presetButton.onClick.AddListener(SpawnPresetSizedObject);
    }

    private void SpawnPresetSizedObject()
    {
        if (preset?.customObject == null)
            return;

        TestPlayer.LocalPlayer.CreateCustomObject(
            preset.customObject.name,
            preset.scale,
            preset.customObject._id
        );
    }

    public override void BuildRow(IHViewElement element)
    {
        if (element is IHCustomObjectSizePreset selectedPreset)
        {
            preset = selectedPreset;
            presetButtonText.text = ((char)('A' + preset.index)).ToString();
            presetButton.interactable = true;
        }
        else
        {
            Debug.LogError("IHCustomObjectEditorPresetRow csak IHCustomObjectSizePreset elemekkel használható!");
        }
    }

    public override Task<List<IHViewElement>> GetElements()
    {
        return Task.FromResult(new List<IHViewElement>());
    }
}