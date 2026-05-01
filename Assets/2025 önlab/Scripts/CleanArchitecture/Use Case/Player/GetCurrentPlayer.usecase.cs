using System;

public class GetCurrentPlayerUsecase
{
    private readonly IPlayerService _service;
    public GetCurrentPlayerUsecase(IPlayerService service)
    {
        _service = service;
    }

    public PlayerDto GetCurrentPlayer()
    {
        return _service.GetCurrentPlayer();
    }
}