using System;
using System.Collections.Generic;

public class ObjectsInsideChangedEventArgs : EventArgs
{
    public string objectId;
    public string taskId;
    public HashSet<string> objectsInside;
    public bool activeChanged;

    public ObjectsInsideChangedEventArgs(string objectId, string taskId, HashSet<string> objectsInside, bool isActive)
    {
        this.objectId = objectId;
        this.taskId = taskId;
        this.objectsInside = objectsInside;
        this.activeChanged = isActive;
    }
}