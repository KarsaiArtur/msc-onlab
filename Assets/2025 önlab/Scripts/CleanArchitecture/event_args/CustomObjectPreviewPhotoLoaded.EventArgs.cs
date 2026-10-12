using System;
using UnityEngine;

public class CustomObjectPreviewPhotoLoadedEventArgs : EventArgs
{
    public string customObjectId;
    public Sprite preview;

    public CustomObjectPreviewPhotoLoadedEventArgs(string customObjectId, Sprite preview)
    {
        this.customObjectId = customObjectId;
        this.preview = preview;
    }
}