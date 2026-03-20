using System;

public class PhaseThroughChangedEventArgs : EventArgs
{
    public bool phaseThrough;
    public string objectId;

    public PhaseThroughChangedEventArgs(bool phaseThrough, string objectId)
    {
        this.phaseThrough = phaseThrough;
        this.objectId = objectId;
    }
}