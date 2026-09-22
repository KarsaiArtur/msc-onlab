using System;
using System.Collections.Generic;
using Newtonsoft.Json;

[Serializable]
public class IHTask : IHViewElement
{
    public string id { get; set; }
    public string tutorialId { get; set; }
    public string objectId { get; set; }
    public string title { get; set; }
    public string description { get; set; }
    public string imagePath { get; set; }
    public List<TargetAreaDto> targetAreas { get; set; } = new List<TargetAreaDto>();
    public string tagName { get; set; }
    public int targetNumber { get; set; } = 0;
    public DetectMode detectMode { get; set; } = DetectMode.DETECT_OBJECTS;
    public ObjectDetectMode objectDetectMode { get; set; } = ObjectDetectMode.PUT_IN_OBJECTS;
    public CollisionDetectMode collisionDetectMode { get; set; } = CollisionDetectMode.COLLIDE;
    // > 1 elágazó
    //public List<string> nextTaskIds { get; set; } = new List<string>();

    public TutorialTaskDto ToData()
    {
        return new TutorialTaskDto
        (
            id,
            tutorialId,
            objectId,
            title,
            description,
            tagName,
            targetNumber,
            detectMode,
            objectDetectMode,
            collisionDetectMode,
            false
        );
    }

    public static IHTask FromData(TutorialTaskDto data)
    {
        var tutorial = new IHTask();
        tutorial.tutorialId = data.tutorialId;
        tutorial.objectId = data.objectId;
        tutorial.title = data.title;
        tutorial.description = data.description;
        tutorial.tagName = data.tagName;
        tutorial.targetNumber = data.targetNumber;
        tutorial.detectMode = data.detectMode;
        tutorial.objectDetectMode = data.objectDetectMode;
        tutorial.collisionDetectMode = data.collisionDetectMode;
        return tutorial;
    }
}
