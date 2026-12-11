using System;

public class TutorialDownloadedEventArgs : EventArgs
{
    public byte[] tutorialData;
    public string tutorialId;

    public TutorialDownloadedEventArgs(byte[] tutorialData, string tutorialId)
    {
        this.tutorialData = tutorialData;
        this.tutorialId = tutorialId;
    }
}