using System;

public class HoldableChangedEventArgs : EventArgs
{
    public CoopTaskPlayerType holdableByPlayer;
    public string objectId;

    public HoldableChangedEventArgs(CoopTaskPlayerType holdableByPlayer, string objectId)
    {
        this.holdableByPlayer = holdableByPlayer;
        this.objectId = objectId;
    }
}