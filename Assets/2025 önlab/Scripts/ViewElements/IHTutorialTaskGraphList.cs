using System;
using System.Collections.Generic;

[Serializable]
public class IHTutorialTaskGraphList : IHViewElement
{
    public string TaskId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public HashSet<string> NextTaskIds { get; set; }
    public bool IsFirst { get; set; }
    public CoopTaskPlayerType TaskPlayerType { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsReady { get; set; }
    public bool IsActive { get; set; }

    public static IHTutorialTaskGraphList fromDto(TutorialTaskDto dto)
    {
        return new IHTutorialTaskGraphList
        {
            TaskId = dto.id,
            Title = dto.title,
            Description = dto.description,
            NextTaskIds = new HashSet<string>(dto.nextTaskIds),
            IsFirst = dto.isFirst,
            TaskPlayerType = dto.taskPlayerType,
            IsCompleted = dto.isCompleted,
            IsReady = dto.isReady,
            IsActive = dto.isActive
        };
    }
}
