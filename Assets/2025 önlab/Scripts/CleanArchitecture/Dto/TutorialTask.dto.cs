using System;
using System.Collections.Generic;

public class TutorialTaskDto : IData
{
    public string id;
    string IData.id => id;
    public string tutorialId;
    public bool isEdited;
    public bool isNew = false;
    public string objectId;
    public string title;
    public string description;
    public string tagName;
    public int targetNumber = 0;
    public DetectMode detectMode = DetectMode.DETECT_OBJECTS;
    public ObjectDetectMode objectDetectMode = ObjectDetectMode.PUT_IN_OBJECTS;
    public bool isActive = false;
    public int startingObjectsInside = 0;
    public bool isCompleted = false;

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
