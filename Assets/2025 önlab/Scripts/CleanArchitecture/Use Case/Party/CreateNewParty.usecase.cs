using System;

public class CreateNewPartyUsecase
{
    //public event Action<TaskCompletionChangedEventArgs> OnTaskCompletionChanged;
    private readonly IPartyService _partyService;
    private readonly IPlayerService _playerService;
    public CreateNewPartyUsecase(IPartyService service, IPlayerService playerService)
    {
        _partyService = service;
        _playerService = playerService;
    }

    public void CreateNewParty()
    {
        var player = _playerService.GetCurrentPlayer();
        _partyService.CreateNewParty(player);
        //OnTaskCompletionChanged?.Invoke(newValue);
    }

    /*public void OnChange(Action<TaskCompletionChangedEventArgs> listener)
    {
        OnTaskCompletionChanged += listener;
    }

    public void RemoveListener(Action<TaskCompletionChangedEventArgs> listener)
    {
        OnTaskCompletionChanged -= listener;
    }*/
}