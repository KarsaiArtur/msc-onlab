using System;

public class ActiveTaskChangedEventArgs : EventArgs
{
    public string taskId;
    public DetectMode detectMode;

    public ActiveTaskChangedEventArgs(string taskId, DetectMode detectMode)
    {
        this.taskId = taskId;
        this.detectMode = detectMode;
    }
}