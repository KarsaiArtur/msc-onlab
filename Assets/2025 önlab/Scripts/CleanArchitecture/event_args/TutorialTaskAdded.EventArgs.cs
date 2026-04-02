using System;

public class TutorialTaskAddedEventArgs : EventArgs
{
    public TutorialTaskDto newTaskData;
    public bool isFirst;

    public TutorialTaskAddedEventArgs(TutorialTaskDto newTaskData, bool isFirst)
    {
        this.newTaskData = newTaskData;
        this.isFirst = isFirst;
    }
}