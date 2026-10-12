using System;
using System.Collections.Generic;

public class NextTaskIdsChangedEventArgs : EventArgs
{
    public string taskId;
    public HashSet<string> nextTaskIds;

    public NextTaskIdsChangedEventArgs(string taskId, HashSet<string> nextTaskIds)
    {
        this.taskId = taskId;
        this.nextTaskIds = nextTaskIds;
    }
}