using System.Collections.Generic;

public class TutorialTaskData
{
    public string _id { get; set; }
    public string tutorialId { get; set; }
    public string objectId { get; set; }
    public bool isEdited { get; set; } = false;
    public bool isNew { get; set; } = false;
    public string title { get; set; }
    public string description { get; set; }
    public string tagName { get; set; }
    public int targetNumber { get; set; } = 0;
    public DetectMode detectMode { get; set; } = DetectMode.DETECT_OBJECTS;
    public CollisionDetectMode collisionDetectMode { get; set; } = CollisionDetectMode.COLLIDE;
    public HashSet<string> nextTaskIds { get; set; } = new HashSet<string>();
    public bool isFirst { get; set; } = false;
    public CoopTaskPlayerType taskPlayerType { get; set; } = CoopTaskPlayerType.NONE;

    public TutorialTaskData(string id, string tutorialId, string objectId, string title, string description, string tagName, int targetNumber, DetectMode detectMode, CollisionDetectMode collisionDetectMode, HashSet<string> nextTaskIds, bool isFirst, CoopTaskPlayerType taskPlayerType, bool isEdited, bool isNew)
    {
        this._id = id;
        this.tutorialId = tutorialId;
        this.objectId = objectId;
        this.title = title;
        this.description = description;
        this.tagName = tagName;
        this.targetNumber = targetNumber;
        this.detectMode = detectMode;
        this.collisionDetectMode = collisionDetectMode;
        this.nextTaskIds = nextTaskIds;
        this.isFirst = isFirst;
        this.taskPlayerType = taskPlayerType;
        this.isEdited = isEdited;
        this.isNew = isNew;
    }
}
