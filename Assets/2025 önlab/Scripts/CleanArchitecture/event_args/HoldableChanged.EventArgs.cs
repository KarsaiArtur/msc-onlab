using System;

public class HoldableChangedEventArgs : EventArgs
{
    public bool holdableByPlayer;
    public string objectId;

    public HoldableChangedEventArgs(bool holdableByPlayer, string objectId)
    {
        this.holdableByPlayer = holdableByPlayer;
        this.objectId = objectId;
    }
}