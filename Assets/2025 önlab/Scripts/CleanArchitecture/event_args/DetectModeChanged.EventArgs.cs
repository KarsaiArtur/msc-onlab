using System;

public class DetectModeChangedEventArgs : EventArgs
{
    public DetectMode detectMode;
    public string taskId;

    public DetectModeChangedEventArgs(DetectMode detectMode, string taskId)
    {
        this.detectMode = detectMode;
        this.taskId = taskId;
    }
}