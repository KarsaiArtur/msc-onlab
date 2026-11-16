using System;

public class GetTutorialTaskAndIndexDto
{
    public int index;
    public int count;
    public bool isActive;
    public bool isReady;
    public bool isCompleted;
    public string title;
    public string description;
    public bool isTutorialCompleted;
    public CoopTaskPlayerType taskPlayerType;

    public GetTutorialTaskAndIndexDto(int index, int count, bool isActive, bool isReady, bool isCompleted, string title, string description, bool isTutorialCompleted, CoopTaskPlayerType taskPlayerType)
    {
        this.index = index;
        this.count = count;
        this.isActive = isActive;
        this.isReady = isReady;
        this.isCompleted = isCompleted;
        this.title = title;
        this.description = description;
        this.isTutorialCompleted = isTutorialCompleted;
        this.taskPlayerType = taskPlayerType;
    }
}