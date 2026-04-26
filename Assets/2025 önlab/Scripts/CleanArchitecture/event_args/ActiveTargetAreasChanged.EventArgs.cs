using System;

public class ActiveTargetAreasChangedEventArgs : EventArgs
{
    public int startingObjectsInside;

    public ActiveTargetAreasChangedEventArgs(int startingObjectsInside)
    {
        this.startingObjectsInside = startingObjectsInside;
    }
}