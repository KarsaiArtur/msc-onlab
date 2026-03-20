using System;
using System.Collections.Generic;

public class TutorialData : IData
{
    public List<TutorialTaskData> tasks { get; set; }
    public string title { get; set; }
    public string description { get; set; }
    public string Id { get; set; }
    public DateTime lastModifiedAt { get; set; }
    public List<TutorialObjectData> tutorialObjects { get; set; }
    public Vector3Data spawnPosition;
}
