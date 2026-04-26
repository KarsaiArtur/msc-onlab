using System;

public class ObjectDetectModeChangedEventArgs : EventArgs
{
    public ObjectDetectMode objectDetectMode;
    public string taskId;

    public ObjectDetectModeChangedEventArgs(ObjectDetectMode objectDetectMode, string taskId)
    {
        this.objectDetectMode = objectDetectMode;
        this.taskId = taskId;
    }
}