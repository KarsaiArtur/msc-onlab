using System;

public class SetSpawnPointUsecase
{
    private readonly ITutorialService _service;
    public event Action<Vector3Data> OnSetSpawnPointChanged;
    public SetSpawnPointUsecase(ITutorialService service)
    {
        _service = service;
    }

    public void SetSpawnPoint(Vector3Data spawnPoint)
    {
        var result = _service.SetSpawnpoint(spawnPoint);
        OnSetSpawnPointChanged?.Invoke(result);
    }

    public void OnChange(Action<Vector3Data> listener)
    {
        OnSetSpawnPointChanged += listener;
    }

    public void RemoveListener(Action<Vector3Data> listener)
    {
        OnSetSpawnPointChanged -= listener;
    }
}