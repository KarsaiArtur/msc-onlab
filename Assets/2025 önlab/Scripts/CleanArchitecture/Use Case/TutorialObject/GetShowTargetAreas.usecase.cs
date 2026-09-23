using System;

public class GetShowTargetAreasUsecase
{
    private readonly ITutorialObjectService _tutorialObjectService;
    public GetShowTargetAreasUsecase(ITutorialObjectService tutorialObjectService)
    {
        _tutorialObjectService = tutorialObjectService;
    }

    public bool GetShowTargetAreas()
    {
        return _tutorialObjectService.GetShowTargetAreas();
    }
}