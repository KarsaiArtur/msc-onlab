using System;

public class CustomObjectPublishedToggledEventArgs : EventArgs
{
    public bool IsPublished;

    public CustomObjectPublishedToggledEventArgs(bool isPublished)
    {
        IsPublished = isPublished;
    }
}