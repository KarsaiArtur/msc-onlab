using System;

public class ObjectsInsideChangedEventArgs : EventArgs
{
    public string objectId;
    public string taskId;
    public int objectsInside;
    public bool activeChanged;

    public ObjectsInsideChangedEventArgs(string objectId, string taskId, int objectsInside, bool isActive)
    {
        this.objectId = objectId;
        this.taskId = taskId;
        this.objectsInside = objectsInside;
        this.activeChanged = isActive;
    }
}