public class PingTypeUsecase
{
    private readonly ITutorialService _tutorialService;

    public PingTypeUsecase(ITutorialService tutorialService)
    {
        _tutorialService = tutorialService;
    }

    public void SetPingType(PingType pingType)
    {
        _tutorialService.SetPingType(pingType);
    }

    public PingType GetPingType()
    {
        return _tutorialService.GetPingType();
    }
}