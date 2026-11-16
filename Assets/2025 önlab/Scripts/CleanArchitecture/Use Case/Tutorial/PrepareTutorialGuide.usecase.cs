using LLMUnity;
using System;

public class PrepareTutorialGuideUsecase
{
    public event Action<string> OnTutorialGuidePrepared;
    private readonly ITutorialService _service;
    public PrepareTutorialGuideUsecase(ITutorialService service)
    {
        _service = service;
    }

    public async void PrepareTutorialGuide(RAG rag)
    {
        var guide = await _service.PrepareTutorialGuide();

        if (string.IsNullOrEmpty(guide))
        {
            _service.SetTutorialGuideAvailable(false);
            return;
        }

        OnTutorialGuidePrepared?.Invoke(guide);
        SetTutorialGuide(rag, guide);
    }

    public async void SetTutorialGuide(RAG rag, string guide)
    {
        rag.ReturnChunks(true);
        rag.Clear();
        await rag.Add(guide);

        _service.SetTutorialGuideAvailable(true);
    }

    public bool IsGuideAvailable()
    {
        return _service.IsGuideAvailable();
    }

    public void OnChange(Action<string> listener)
    {
        OnTutorialGuidePrepared += listener;
    }

    public void RemoveListener(Action<string> listener)
    {
        OnTutorialGuidePrepared -= listener;
    }
}