using System;

public class SetUserUsecase
{
    private readonly IProfileService _profileService;
    private readonly IPlayerService _playerService;

    public SetUserUsecase(IProfileService profileService, IPlayerService playerService)
    {
        _profileService = profileService;
        _playerService = playerService;
    }

    public void SetUser()
    {
        var currentPlayer = _playerService.GetCurrentPlayer();
        if (currentPlayer != null)
        {
            _profileService.SetPlayer(currentPlayer);
        }
    }

    public PlayerDto GetPlayer()
    {
        return _profileService.GetPlayer();
    }
}