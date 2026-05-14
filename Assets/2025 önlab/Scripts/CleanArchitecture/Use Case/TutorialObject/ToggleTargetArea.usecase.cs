using System;

public class ToggleTargetAreaUsecase
{
    public event Action<TargetAreaColliderChangedEventArgs> OnTargetAreasToggled;
    private readonly ITutorialObjectService _tutorialObjectService;
    public ToggleTargetAreaUsecase(ITargetAreaService targetAreaService, ITutorialObjectService tutorialObjectService)
    {
        _tutorialObjectService = tutorialObjectService;
    }

    public void ToggleTargetAreas()
    {
        var newValue = _tutorialObjectService.ToggleTargetAreas();
        OnTargetAreasToggled?.Invoke(newValue);
    }
    

    public void SetTargetAreas(string objectId, bool showTargetAreas)
    {
        var newValue = _tutorialObjectService.SetTargetAreas(objectId, showTargetAreas);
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