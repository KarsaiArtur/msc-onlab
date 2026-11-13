using System;
using System.Linq;

public class StartTutorialTimeUsecase
{
    public event Action<TutorialTimeDto> OnTutorialTimerStarted;
    private readonly ITutorialTimeService _service;
    private readonly ITutorialService _tutorialService;
    private readonly IPartyService _partyService;
    public StartTutorialTimeUsecase
    (
        ITutorialTimeService service,
        ITutorialService tutorialService,
        IPartyService partyService
    )
    {
        _service = service;
        _tutorialService = tutorialService;
        _partyService = partyService;
    }

    public void UploadTime()
    {
        var tutorial = _tutorialService.GetTutorial();
        if (tutorial.isUploaded && tutorial.isFinalized)
        {
            var partyMembers = _partyService.GetPartyMembers();
            if (!tutorial.isCoop && partyMembers.Count == 1 && partyMembers[0].coopTaskPlayerType == CoopTaskPlayerType.PLAYER_ONE && partyMembers[0].role == PartyRole.Student)
            {
                _service.UploadTime();
            }
            else if (tutorial.isCoop && partyMembers.Count == 2 && partyMembers.All(p => p.role == PartyRole.Student) &&
                partyMembers.Where(p => p.coopTaskPlayerType == CoopTaskPlayerType.PLAYER_ONE).ToList().Count == 1 && 
                partyMembers.Where(p => p.coopTaskPlayerType == CoopTaskPlayerType.PLAYER_TWO).ToList().Count == 1)
            {
                _service.UploadTime();
            }
        }
    }

    public void StartTimer(TutorialTimeDto tutorialTime, bool isCoop)
    {
        tutorialTime = _service.StartTimer(tutorialTime, isCoop);
        OnTutorialTimerStarted?.Invoke(tutorialTime);
    }

    public void SetStartTime(TutorialTimeDto tutorialTime)
    {
        _service.SetStartTime(tutorialTime);
    }

    public void OnChange(Action<TutorialTimeDto> listener)
    {
        OnTutorialTimerStarted += listener;
    }

    public void RemoveListener(Action<TutorialTimeDto> listener)
    {
        OnTutorialTimerStarted -= listener;
    }
}