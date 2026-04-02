using System;
using System.Collections.Generic;

public class UpdateTutorialRequestDto
{
    public List<TutorialTaskDto> _tasks;
    public List<TutorialTaskDto> _tasksDeleted;
    public List<TutorialObjectDto> _objects;
    public List<TutorialObjectDto> _objectsDeleted;
    public List<TargetAreaDto> _targetAreas;
    public List<TargetAreaDto> _targetAreasDeleted;

    public UpdateTutorialRequestDto(List<TutorialTaskDto> tasks, List<TutorialTaskDto> tasksDeleted, List<TutorialObjectDto> objects, List<TutorialObjectDto> objectsDeleted, List<TargetAreaDto> targetAreas, List<TargetAreaDto> targetAreasDeleted)
    {
        _tasks = tasks;
        _tasksDeleted = tasksDeleted;
        _objects = objects;
        _objectsDeleted = objectsDeleted;
        _targetAreas = targetAreas;
        _targetAreasDeleted = targetAreasDeleted;
    }
}