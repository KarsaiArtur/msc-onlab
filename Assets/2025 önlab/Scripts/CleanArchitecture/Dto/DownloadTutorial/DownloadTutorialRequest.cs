using System;
using System.Collections.Generic;

[Serializable]
public class DownloadTutorialRequest
{
    public TutorialData tutorial;
    public List<TutorialObjectData> tutorialObjects = new();
    public List<TargetAreaData> targetAreas = new();
    public List<TutorialTaskData> tutorialTasks = new();
}