using System;
using System.Collections.Generic;

public class ActiveTaskChangedEventArgs : EventArgs
{
    public List<string> taskIds;
    public string prevTaskId;

    public ActiveTaskChangedEventArgs(List<string> taskIds, string prevTaskId)
    {
        this.taskIds = taskIds;
        this.prevTaskId = prevTaskId;
    }
}