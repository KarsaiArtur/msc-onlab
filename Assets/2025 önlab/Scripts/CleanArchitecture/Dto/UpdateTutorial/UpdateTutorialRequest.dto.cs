using System;
using System.Collections.Generic;

[Serializable]
public class UpdateTutorialRequest
{
    public TutorialData tutorial;
    public UpdatedTutorialObjectsDto tutorialObjects;
    public UpdatedTargetAreasDto targetAreas;
    public UpdatedTutorialTasksDto tutorialTasks;
}

[Serializable]
public class UpdatedTutorialObjectsDto
{
    public List<TutorialObjectData> updatedTutorialObjects = new();
    public List<string> removedTutorialObjects = new();
}

[Serializable]
public class UpdatedTargetAreasDto
{
    public List<TargetAreaData> updatedTargetAreas = new();
    public List<string> removedTargetAreas = new();
}

[Serializable]
public class UpdatedTutorialTasksDto
{
    public List<TutorialTaskData> updatedTutorialTasks = new();
    public List<string> removedTutorialTasks = new();
}