using System;

public class SelectedChangedEventArgs : EventArgs
{
    public string objectId;
    public int index;
    public bool isTargetArea;

    public SelectedChangedEventArgs(string objectId, int index, bool isTargetArea)
    {
        this.objectId = objectId;
        this.index = index;
        this.isTargetArea = isTargetArea;
    }
}