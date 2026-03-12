using System;
using UnityEngine;

public class GravityPresenter : MonoBehaviour
{
    private ToggleGravityUsecase _usecase;

    public void SetUseCase(ToggleGravityUsecase usecase)
    {
        _usecase = usecase;
    }

    public void ToggleGravity(string objectId)
    {
        _usecase.ToggleGravity(objectId);
    }

    public void SetGravity(bool useGravity)
    {
        _usecase.SetGravity(useGravity);
    }

    public void AddListenerOnGravityChanged(Action<GravityChangedEventArgs> listener)
    {
        _usecase.OnChange(listener);
    }
}