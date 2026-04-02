using System;
using System.Collections.Generic;
using Newtonsoft.Json;

[Serializable]
public class IHTask : IHViewElement
{
    //public List<IHTaskStep> steps { get; set; } = new List<IHTaskStep>();
    public string id { get; set; }
    public string objectId { get; set; }
    public string title { get; set; }
    public string description { get; set; }
    public string imagePath { get; set; }
    public List<TargetAreaDto> targetAreas { get; set; } = new List<TargetAreaDto>();
    public string tagName { get; set; }
    public int targetNumber { get; set; } = 0;
    public DetectMode detectMode { get; set; } = DetectMode.DETECT_OBJECTS;
    public ObjectDetectMode objectDetectMode { get; set; } = ObjectDetectMode.PUT_IN_OBJECTS;
    
    public TutorialTaskDto ToData()
    {
        return new TutorialTaskData
        (
            id,
            objectId,

            title,
            description,
            imagePath,
            targetAreas,
            tagName,
            targetNumber,
            detectMode,
            objectDetectMode
        );
    }

    public void FromData(TutorialTaskDto taskData)
    {
        id = taskData.id;
        objectId = taskData.objectId;
        title = taskData.title;
        description = taskData.description;
        imagePath = taskData.imagePath;
        tagName = taskData.tagName;
        targetNumber = taskData.targetNumber;
        detectMode = taskData.detectMode;
        objectDetectMode = taskData.objectDetectMode;
    }
}
