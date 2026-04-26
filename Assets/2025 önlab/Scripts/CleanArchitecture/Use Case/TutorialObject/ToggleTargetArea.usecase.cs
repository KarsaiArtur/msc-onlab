using System;

public class ToggleTargetAreaUsecase
{
    public event Action<TargetAreaColliderChangedEventArgs> OnTargetAreasToggled;
    private readonly ITargetAreaService _targetAreaService;
    private readonly ITutorialObjectService _tutorialObjectService;
    public ToggleTargetAreaUsecase(ITargetAreaService targetAreaService, ITutorialObjectService tutorialObjectService)
    {
        this._targetAreaService = targetAreaService;
        this._tutorialObjectService = tutorialObjectService;
    }

    public void ToggleTargetAreas()
    {
        var newValue = _tutorialObjectService.ToggleTargetAreas();
        OnTargetAreasToggled?.Invoke(newValue);
    }
    
    public void OnChange(Action<TargetAreaColliderChangedEventArgs> listener)
    {
        OnTargetAreasToggled += listener;
    }

    public void RemoveListener(Action<TargetAreaColliderChangedEventArgs> listener)
    {
        OnTargetAreasToggled -= listener;
    }
}