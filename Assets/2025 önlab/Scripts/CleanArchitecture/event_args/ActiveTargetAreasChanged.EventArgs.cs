using System;
using System.Collections.Generic;

public class ActiveTargetAreasChangedEventArgs : EventArgs
{
    public List<string> targetAreaIds;
    public List<string> taskIds;

    public ActiveTargetAreasChangedEventArgs(List<string> targetAreaIds, List<string> taskIds)
    {
        this.targetAreaIds = targetAreaIds;
        this.taskIds = taskIds;
    }
}