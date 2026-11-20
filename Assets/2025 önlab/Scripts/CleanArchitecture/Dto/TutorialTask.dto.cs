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
    public CollisionDetectMode collisionDetectMode = CollisionDetectMode.COLLIDE;
    public bool isActive = false;
    public bool isCompleted = false;
    public bool isReady = false;
    public HashSet<string> nextTaskIds = new HashSet<string>();
    public bool isFirst = false;
    public CoopTaskPlayerType taskPlayerType = CoopTaskPlayerType.NONE;

    public TutorialTaskDto() {}

    public TutorialTaskDto(string id, string tutorialId, string objectId, string title, string description, string tagName, int targetNumber, DetectMode detectMode, CollisionDetectMode collisionDetectMode, HashSet<string> nextTaskIds, bool isFirst, CoopTaskPlayerType taskPlayerType, bool isEdited = false, bool isNew = false)
    {
        this.id = id;
        this.tutorialId = tutorialId;
        this.objectId = objectId;
        this.title = title;
        this.description = description;
        this.tagName = tagName;
        this.targetNumber = targetNumber;
        this.detectMode = detectMode;
        this.collisionDetectMode = collisionDetectMode;
        this.nextTaskIds = nextTaskIds == null ? new HashSet<string>() : nextTaskIds;
        this.isFirst = isFirst;
        this.taskPlayerType = taskPlayerType;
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
            collisionDetectMode,
            nextTaskIds == null ? new List<string>() : new List<string>(nextTaskIds),
            isFirst,
            taskPlayerType,
            isEdited,
            isNew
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
            data.collisionDetectMode,
            data.nextTaskIds == null ? new HashSet<string>() : new HashSet<string>(data.nextTaskIds),
            data.isFirst,
            data.taskPlayerType,
            data.isEdited,
            data.isNew
        );
    }
}
