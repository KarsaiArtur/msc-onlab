public class SetTutorialUsecase
{
    private readonly ITutorialService _service;
    public SetTutorialUsecase(ITutorialService service)
    {
        _service = service;
    }

    public void SetTutorial(TutorialDto tutorial)
    {
        _service.SetTutorial(tutorial);
    }
}