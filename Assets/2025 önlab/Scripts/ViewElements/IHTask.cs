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
    public CollisionDetectMode collisionDetectMode { get; set; } = CollisionDetectMode.COLLIDE;
    public HashSet<string> nextTaskIds { get; set; } = new HashSet<string>();
    public bool isFirst = false;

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
            collisionDetectMode,
            nextTaskIds,
            isFirst,
            false
        );
    }

    public static IHTask FromData(TutorialTaskDto data)
    {
        var task = new IHTask();
        task.tutorialId = data.tutorialId;
        task.objectId = data.objectId;
        task.title = data.title;
        task.description = data.description;
        task.tagName = data.tagName;
        task.targetNumber = data.targetNumber;
        task.detectMode = data.detectMode;
        task.collisionDetectMode = data.collisionDetectMode;
        task.nextTaskIds = data.nextTaskIds;
        task.isFirst = data.isFirst;
        return task;
    }
}
