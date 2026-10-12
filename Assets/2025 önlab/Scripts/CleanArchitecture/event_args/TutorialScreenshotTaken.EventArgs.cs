using System;

public class TutorialScreenshotTakenEventArgs : EventArgs
{
    public byte[] previewImage;

    public TutorialScreenshotTakenEventArgs(byte[] previewImage)
    {
        this.previewImage = previewImage;
    }
}