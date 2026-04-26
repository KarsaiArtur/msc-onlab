using System;
using System.Collections.Generic;

public class TutorialLoadedEventArgs : EventArgs
{
    public TutorialDto tutorial;
    public List<TutorialObjectDto> tutorialObjects;
    public List<TargetAreaDto> targetAreas;
    public List<TutorialTaskDto> tutorialTasks;

    public TutorialLoadedEventArgs(TutorialDto tutorial, List<TutorialObjectDto> tutorialObjects, List<TargetAreaDto> targetAreas, List<TutorialTaskDto> tutorialTasks)
    {
        this.tutorial = tutorial;
        this.tutorialObjects = tutorialObjects;
        this.targetAreas = targetAreas;
        this.tutorialTasks = tutorialTasks;
    }
}