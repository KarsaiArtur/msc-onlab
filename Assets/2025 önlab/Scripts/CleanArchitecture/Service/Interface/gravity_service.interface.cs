public interface IGravityService
{
    GravityChangedEventArgs ToggleGravity(string objectId);
    bool GetGravity();
    void SetGravity(bool useGravity);
}