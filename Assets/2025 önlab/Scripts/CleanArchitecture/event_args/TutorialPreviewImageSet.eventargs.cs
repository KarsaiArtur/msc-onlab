using System;

public class TutorialPreviewImageSetEventArgs : EventArgs
{
    public byte[] previewImage;

    public TutorialPreviewImageSetEventArgs(byte[] previewImage)
    {
        this.previewImage = previewImage;
    }
}