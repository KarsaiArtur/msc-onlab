using System;

public class SetPartyStateUsecase
{
    private readonly IPartyService _service;
    public event Action<EventArgs> OnPartyStateChanged;

    public SetPartyStateUsecase(IPartyService service)
    {
        _service = service;
    }

    public void SetPartyState(string partyLeaderId, string partyCode, string startedTutorialId, bool isEditorMode, bool isPrivateLobby)
    {
        _service.SetPartyState(partyLeaderId, partyCode, startedTutorialId, isEditorMode, isPrivateLobby);
        OnPartyStateChanged?.Invoke(EventArgs.Empty);
    }

    public void OnChange(Action<EventArgs> listener)
    {
        OnPartyStateChanged += listener;
    }

    public void RemoveListener(Action<EventArgs> listener)
    {
        OnPartyStateChanged -= listener;
    }
}