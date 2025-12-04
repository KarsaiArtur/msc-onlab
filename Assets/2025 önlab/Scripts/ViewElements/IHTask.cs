using System;
using System.Collections.Generic;
using Newtonsoft.Json;

[Serializable]
public class IHTask : IHViewElement
{
    //public List<IHTaskStep> steps { get; set; } = new List<IHTaskStep>();
    public string id { get; set; }
    public string title { get; set; }
    public bool completed { get; set; } = false;
    public string description { get; set; }
    public string imagePath { get; set; }
    public List<TargetAreaData> targetAreas { get; set; } = new List<TargetAreaData>();
    public string tagName { get; set; }
    public int targetNumber { get; set; } = 0;
    public DetectMode detectMode { get; set; } = DetectMode.DETECT_OBJECTS;
    public ObjectDetectMode objectDetectMode { get; set; } = ObjectDetectMode.PUT_IN_OBJECTS;
}

public enum DetectMode
{
    DETECT_OBJECTS,
    DETECT_PLAYERS,
}

public enum ObjectDetectMode
{
    TAKE_AWAY_OBJECTS,
    PUT_IN_OBJECTS,
}
