using System;
using System.Collections.Generic;

public class TutorialTaskData : IData
{
    public string Id { get; set; }
    public string title { get; set; }
    public string description { get; set; }
    public string imagePath { get; set; }
    public List<TargetAreaData> targetAreas { get; set; } = new List<TargetAreaData>();
    public string tagName { get; set; }
    public int targetNumber { get; set; } = 0;
    public DetectMode detectMode { get; set; } = DetectMode.DETECT_OBJECTS;
    public ObjectDetectMode objectDetectMode { get; set; } = ObjectDetectMode.PUT_IN_OBJECTS;
}
