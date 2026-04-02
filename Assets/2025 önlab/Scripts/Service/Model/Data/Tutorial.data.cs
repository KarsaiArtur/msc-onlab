using System;
using System.Collections.Generic;

public class TutorialData : IData
{
    public string title { get; set; }
    public string description { get; set; }
    public string id { get; set; }
    public DateTime lastModifiedAt { get; set; }
    public Vector3Data spawnPosition;
}
