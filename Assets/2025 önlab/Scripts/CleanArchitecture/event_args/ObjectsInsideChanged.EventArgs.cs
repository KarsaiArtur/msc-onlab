using System;

public class ObjectsInsideChangedEventArgs : EventArgs
{
    public string objectId;
    public int objectsInside;
    public bool activeChanged;

    public ObjectsInsideChangedEventArgs(string objectId, int objectsInside, bool isActive)
    {
        this.objectId = objectId;
        this.objectsInside = objectsInside;
        this.activeChanged = isActive;
    }
}