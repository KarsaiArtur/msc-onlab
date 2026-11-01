using System;
using System.Collections.Generic;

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
    public CoopTaskPlayerType taskPlayerType { get; set; } = CoopTaskPlayerType.NONE;

    public TutorialTaskDto ToDto()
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
            taskPlayerType,
            false
        );
    }

    public static IHTask FromDto(TutorialTaskDto dto)
    {
        var task = new IHTask();
        task.tutorialId = dto.tutorialId;
        task.objectId = dto.objectId;
        task.title = dto.title;
        task.description = dto.description;
        task.tagName = dto.tagName;
        task.targetNumber = dto.targetNumber;
        task.detectMode = dto.detectMode;
        task.collisionDetectMode = dto.collisionDetectMode;
        task.nextTaskIds = dto.nextTaskIds;
        task.isFirst = dto.isFirst;
        task.taskPlayerType = dto.taskPlayerType;
        return task;
    }
}
