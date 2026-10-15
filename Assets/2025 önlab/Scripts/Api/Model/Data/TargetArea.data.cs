using UnityEngine;

public class TargetAreaData
{
    public string _id { get; set; }
    public string tutorialId { get; set; }
    public Vector3Data position;
    public Vector3Data rotation;
    public Vector3Data scale;
    public Vector3Data childScale;
    public bool isEdited = false;
    public bool isNew = false;
    public string taskId;
    public string tagName;
    public bool isLocked;
    public DetectMode detectMode = DetectMode.DETECT_OBJECTS;
    public CollisionDetectMode collisionDetectMode = CollisionDetectMode.COLLIDE;
    public bool isVisible;
    public bool proportionalScale;
    public bool isCustomObjectPrefab;
    public string prefabId;

    public TargetAreaData(string id, string tutorialId, Vector3 position, Vector3 rotation, Vector3 scale, Vector3 childScale, string taskId, string tagName, bool isLocked, bool isVisible, bool proportionalScale, string prefabId, bool isCustomObjectPrefab, bool isEdited, bool isNew)
    {
        this._id = id;
        this.tutorialId = tutorialId;
        this.position = new Vector3Data(position);
        this.rotation = new Vector3Data(rotation);
        this.scale = new Vector3Data(scale);
        this.childScale = new Vector3Data(childScale);
        this.taskId = taskId;
        this.tagName = tagName;
        this.isLocked = isLocked;
        this.isVisible = isVisible;
        this.proportionalScale = proportionalScale;
        this.prefabId = prefabId;
        this.isCustomObjectPrefab = isCustomObjectPrefab;
        this.isEdited = isEdited;
        this.isNew = isNew;
    }
}
