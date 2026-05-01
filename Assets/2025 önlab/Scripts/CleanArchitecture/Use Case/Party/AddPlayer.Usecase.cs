using System;

public class AddPlayerUsecase
{
    //public event Action<TargetNumberChangedEventArgs> OnTargetNumberChanged;
    private readonly IPartyService _service;
    private readonly IPlayerService _playerService;
    public AddPlayerUsecase(IPartyService service, IPlayerService playerService)
    {
        _service = service;
        _playerService = playerService;
    }

    public void AddPlayer()
    {
        var currentPlayer = _playerService.GetCurrentPlayer();
        _service.AddPlayer(currentPlayer);
        //OnTargetNumberChanged?.Invoke(newValue);
    }
    
    /*public void OnChange(Action<TargetNumberChangedEventArgs> listener)
    {
        OnTargetNumberChanged += listener;
    }

    public void RemoveListener(Action<TargetNumberChangedEventArgs> listener)
    {
        OnTargetNumberChanged -= listener;
    }*/
}