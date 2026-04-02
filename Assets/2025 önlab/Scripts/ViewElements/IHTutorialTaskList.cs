

using System;

[Serializable]
public class IHTutorialTaskList : IHViewElement
{
    public string TutorialTaskID { get; set; }
    public string Title { get; set; }
    public bool IsLast { get; set; }
    public bool IsFirst { get; set; }

    public static IHTutorialTaskList fromData(TutorialTaskDto data, bool isLast, bool isFirst)
    {
        return new IHTutorialTaskList
        {
            TutorialTaskID = data.id,
            Title = data.title,
            IsLast = isLast,
            IsFirst = isFirst
        };
    }
}
