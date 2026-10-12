using System;
using UnityEngine;

public class TutorialPreviewPhotoLoadedEventArgs : EventArgs
{
    public string tutorialId;
    public Sprite preview;

    public TutorialPreviewPhotoLoadedEventArgs(string tutorialId, Sprite preview)
    {
        this.tutorialId = tutorialId;
        this.preview = preview;
    }
}