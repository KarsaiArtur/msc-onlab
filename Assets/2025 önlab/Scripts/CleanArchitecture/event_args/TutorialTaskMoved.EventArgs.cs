using System;

public class TutorialTaskMovedEventArgs : EventArgs
{
    public TutorialTaskDto task1;
    public TutorialTaskDto task2;
    public string firstTaskID;
    public string lastTaskID;

    public TutorialTaskMovedEventArgs(TutorialTaskDto task1, TutorialTaskDto task2, string firstTaskID, string lastTaskID)
    {
        this.task1 = task1;
        this.task2 = task2;
        this.firstTaskID = firstTaskID;
        this.lastTaskID = lastTaskID;
    }
}