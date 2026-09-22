using System;
using System.Collections.Generic;

public class TutorialTaskData
{
    public string _id { get; set; }
    public string tutorialId { get; set; }
    public string objectId { get; set; }
    public string title { get; set; }
    public string description { get; set; }
    public string tagName { get; set; }
    public int targetNumber { get; set; } = 0;
    public DetectMode detectMode { get; set; } = DetectMode.DETECT_OBJECTS;
    public ObjectDetectMode objectDetectMode { get; set; } = ObjectDetectMode.PUT_IN_OBJECTS;
    public CollisionDetectMode collisionDetectMode { get; set; } = CollisionDetectMode.COLLIDE;

    public TutorialTaskData(string id, string tutorialId, string objectId, string title, string description, string tagName, int targetNumber, DetectMode detectMode, ObjectDetectMode objectDetectMode, CollisionDetectMode collisionDetectMode)
    {
        this._id = id;
        this.tutorialId = tutorialId;
        this.objectId = objectId;
        this.title = title;
        this.description = description;
        this.tagName = tagName;
        this.targetNumber = targetNumber;
        this.detectMode = detectMode;
        this.objectDetectMode = objectDetectMode;
        this.collisionDetectMode = collisionDetectMode;
    }
}
