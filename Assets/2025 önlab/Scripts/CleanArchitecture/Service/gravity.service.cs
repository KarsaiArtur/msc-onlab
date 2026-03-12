

using UnityEngine;

public class GravityService : IGravityService
{
    private bool _useGravity;
    public GravityChangedEventArgs ToggleGravity(string objectId)
    {
        _useGravity = !_useGravity;
        return new GravityChangedEventArgs(_useGravity, objectId);
    }

    public bool GetGravity()
    {
        return _useGravity;
    }

    public void SetGravity(bool useGravity)
    {
        Debug.Log("SetState: " + useGravity);
        _useGravity = useGravity;
    }
}