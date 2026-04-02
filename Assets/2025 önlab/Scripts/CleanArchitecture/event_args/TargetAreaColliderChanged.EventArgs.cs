using System;

public class TargetAreaColliderChangedEventArgs : EventArgs
{
    public bool ColliderEnabled;
    public string taskId;
    public string objectId;

    public TargetAreaColliderChangedEventArgs(bool ColliderEnabled, string taskId, string objectId)
    {
        this.ColliderEnabled = ColliderEnabled;
        this.taskId = taskId;
        this.objectId = objectId;
    }
}