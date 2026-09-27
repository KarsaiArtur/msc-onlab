public class LoadedClientsUsecase
{
    private readonly ITutorialService _tutorialService;

    public LoadedClientsUsecase(ITutorialService tutorialService)
    {
        _tutorialService = tutorialService;
    }

    public void IncrementLoadedClientCount()
    {
        _tutorialService.IncrementLoadedClientCount();
    }

    public int GetLoadedClientCount()
    {
        return _tutorialService.GetLoadedClientCount();
    }

    public void ClearLoadedClientCount()
    {
        _tutorialService.ClearLoadedClientCount();
    }
}