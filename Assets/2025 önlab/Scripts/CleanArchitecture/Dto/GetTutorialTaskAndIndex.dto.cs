using System;

public class GetTutorialTaskAndIndexDto
{
    public int index;
    public int count;
    public bool isActive;
    public bool isCompleted;
    public string title;
    public string description;

    public GetTutorialTaskAndIndexDto(int index, int count, bool isActive, bool isCompleted, string title, string description)
    {
        this.index = index;
        this.count = count;
        this.isActive = isActive;
        this.isCompleted = isCompleted;
        this.title = title;
        this.description = description;
    }
}