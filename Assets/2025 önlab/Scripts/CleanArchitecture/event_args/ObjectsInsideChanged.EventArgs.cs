using System;

public class ObjectsInsideChangedEventArgs : EventArgs
{
    public string taskId;
    public int objectsInside;
    public bool activeChanged;

    public ObjectsInsideChangedEventArgs(string taskId, int objectsInside, bool isActive)
    {
        this.taskId = taskId;
        this.objectsInside = objectsInside;
        this.activeChanged = isActive;
    }
}