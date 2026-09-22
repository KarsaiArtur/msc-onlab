using System;

public class CollisionDetectModeChangedEventArgs : EventArgs
{
    public CollisionDetectMode collisionDetectMode;
    public string taskId;

    public CollisionDetectModeChangedEventArgs(CollisionDetectMode collisionDetectMode, string taskId)
    {
        this.collisionDetectMode = collisionDetectMode;
        this.taskId = taskId;
    }
}