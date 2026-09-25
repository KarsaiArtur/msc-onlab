using System;
using System.Collections.Generic;

public class ActiveTargetAreasChangedEventArgs : EventArgs
{
    public int startingObjectsInside;
    public List<string> targetAreaIds;

    public ActiveTargetAreasChangedEventArgs(int startingObjectsInside, List<string> targetAreaIds)
    {
        this.startingObjectsInside = startingObjectsInside;
        this.targetAreaIds = targetAreaIds;
    }
}