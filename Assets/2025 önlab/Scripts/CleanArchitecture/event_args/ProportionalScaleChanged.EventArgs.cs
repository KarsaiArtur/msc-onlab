using System;

public class ProportionalScaleChangedEventArgs : EventArgs
{
    public bool proportionalScale;
    public string objectId;

    public ProportionalScaleChangedEventArgs(bool proportionalScale, string objectId)
    {
        this.proportionalScale = proportionalScale;
        this.objectId = objectId;
    }
}