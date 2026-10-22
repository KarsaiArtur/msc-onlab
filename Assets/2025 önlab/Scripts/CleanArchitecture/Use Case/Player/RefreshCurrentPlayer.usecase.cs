using System;
using System.Threading.Tasks;

public class RefreshCurrentPlayerUsecase
{
    private readonly IPlayerService _service;
    public RefreshCurrentPlayerUsecase(IPlayerService service)
    {
        _service = service;
    }

    public async Task RefreshCurrentPlayer()
    {
        await _service.RefreshCurrentPlayer();
    }
}