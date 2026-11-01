using System;

public class StartTutorialTimeUsecase
{
    public event Action<TutorialTimeDto> OnTutorialTimerStarted;
    private readonly ITutorialTimeService _service;
    public StartTutorialTimeUsecase
    (
        ITutorialTimeService service
    )
    {
        _service = service;
    }

    public void UploadTime()
    {
        _service.UploadTime();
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