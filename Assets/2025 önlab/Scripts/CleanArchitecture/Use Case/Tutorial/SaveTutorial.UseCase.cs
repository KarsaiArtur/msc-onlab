public class SaveTutorialUsecase
{
    private readonly ITutorialService _service;
    public SaveTutorialUsecase(ITutorialService service)
    {
        _service = service;
    }

    public void SaveTutorial()
    {
        _service.SaveTutorial();
    }
}