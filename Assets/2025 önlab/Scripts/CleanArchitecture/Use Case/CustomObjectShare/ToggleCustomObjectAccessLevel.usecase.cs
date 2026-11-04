using System;
using System.Threading.Tasks;
using UnityEngine;

public class ToggleCustomObjectAccessLevelUsecase
{
    public event Action<CustomObjectAccessLevelChangedEventArgs> OnAccessLevelChanged;
    private readonly ICustomObjectShareService _service;
    private readonly ICustomObjectService _customObjectService;

    public ToggleCustomObjectAccessLevelUsecase(ICustomObjectShareService service, ICustomObjectService customObjectService)
    {
        _service = service;
        _customObjectService = customObjectService;
    }

    public async Task ToggleAccessLevel(string userId)
    {
        var customObjectId = _customObjectService.GetCustomObject()?._id;
        var accessLevel = await _service.ToggleAccessLevel(customObjectId, userId);

        OnAccessLevelChanged?.Invoke(new CustomObjectAccessLevelChangedEventArgs(customObjectId, userId, accessLevel));
    }

    public void OnChange(Action<CustomObjectAccessLevelChangedEventArgs> listener)
    {
        OnAccessLevelChanged += listener;
    }

    public void RemoveListener(Action<CustomObjectAccessLevelChangedEventArgs> listener)
    {
        OnAccessLevelChanged -= listener;
    }
}