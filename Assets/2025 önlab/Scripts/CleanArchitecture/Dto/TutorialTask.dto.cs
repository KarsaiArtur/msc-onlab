using System;
using System.Collections.Generic;

public class TutorialTaskDto : IData
{
    public string id { get; set; }
    public string tutorialId { get; set; }
    public bool isEdited { get; set; }
    public bool isNew = false;
    public string objectId { get; set; }
    public string title { get; set; }
    public string description { get; set; }
    public string tagName { get; set; }
    public int targetNumber { get; set; } = 0;
    public DetectMode detectMode { get; set; } = DetectMode.DETECT_OBJECTS;
    public ObjectDetectMode objectDetectMode { get; set; } = ObjectDetectMode.PUT_IN_OBJECTS;
    public bool isActive { get; set; } = false;
    public int startingObjectsInside { get; set; } = 0;
    public bool isCompleted { get; set; } = false;

    public TutorialTaskDto() {}

    public TutorialTaskDto(string id, string tutorialId, string objectId, string title, string description, string tagName, int targetNumber, DetectMode detectMode, ObjectDetectMode objectDetectMode, bool isEdited = false, bool isNew = false)
    {
        this.id = id;
        this.tutorialId = tutorialId;
        this.objectId = objectId;
        this.title = title;
        this.description = description;
        this.tagName = tagName;
        this.targetNumber = targetNumber;
        this.detectMode = detectMode;
        this.objectDetectMode = objectDetectMode;
        this.isEdited = isEdited;
        this.isNew = isNew;
    }

    public TutorialTaskData ToData()
    {
        return new TutorialTaskData
        (
            id,
            tutorialId,
            objectId,
            title,
            description,
            tagName,
            targetNumber,
            detectMode,
            objectDetectMode
        );
    }

    public static TutorialTaskDto FromData(TutorialTaskData data)
    {
        return new TutorialTaskDto
        (
            data._id,
            data.tutorialId,
            data.objectId,
            data.title,
            data.description,
            data.tagName,
            data.targetNumber,
            data.detectMode,
            data.objectDetectMode
        );
    }
}
