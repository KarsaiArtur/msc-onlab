using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class UpdateCustomObjectScalePresetsUsecase
{
    public event Action<EventArgs> OnCustomObjectScalePresetsUpdated;

    private readonly ICustomObjectService _service;

    public UpdateCustomObjectScalePresetsUsecase(ICustomObjectService service)
    {
        _service = service;
    }

    public async Task UpdateScalePresets(string customObjectId, List<Vector3Data> scalePresets)
    {
        if (scalePresets == null || scalePresets.Count > 3)
            throw new ArgumentException("Maximum 3 scale presets are allowed.");

        var request = new UpdateCustomObjectScalePresetsRequestDto(scalePresets);

        await _service.UpdateCustomObjectScalePresets(customObjectId, request);

        OnCustomObjectScalePresetsUpdated?.Invoke(EventArgs.Empty);
    }

    public async Task AddPreset(string customObjectId, Vector3Data scale)
    {
        var customObject = _service.GetCustomObject();

        if (customObject == null || customObject._id != customObjectId)
            return;

        var presets = customObject.scalePresets?.ToList() ?? new List<Vector3Data>();

        if (presets.Count >= 3)
            return;

        presets.Add(scale);

        await UpdateScalePresets(customObjectId, presets);
    }

    public async Task EditPreset(string customObjectId, int index, Vector3Data scale)
    {
        var customObject = _service.GetCustomObject();

        if (customObject == null || customObject._id != customObjectId)
            return;

        var presets = customObject.scalePresets?.ToList() ?? new List<Vector3Data>();

        if (index < 0 || index >= presets.Count)
            return;

        presets[index] = scale;

        await UpdateScalePresets(customObjectId, presets);
    }

    public async Task DeletePreset(string customObjectId, int index)
    {
        var customObject = _service.GetCustomObject();

        if (customObject == null || customObject._id != customObjectId)
            return;

        var presets = customObject.scalePresets?.ToList() ?? new List<Vector3Data>();

        if (index < 0 || index >= presets.Count)
            return;

        presets.RemoveAt(index);

        await UpdateScalePresets(customObjectId, presets);
    }

    public void OnChange(Action<EventArgs> listener)
    {
        OnCustomObjectScalePresetsUpdated += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnCustomObjectScalePresetsUpdated -= listener;
    }
}