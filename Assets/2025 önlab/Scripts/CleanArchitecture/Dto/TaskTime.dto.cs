
public class TaskTimeDto : IData
{
    public string id;
    string IData.id => id;
    public string taskId;
    public double timeInSeconds;
    public string taskName;
    public CoopTaskPlayerType taskPlayerType;

    public TaskTimeDto() { }

    public TaskTimeDto(string id, string taskId, double timeInSeconds, string taskName, CoopTaskPlayerType taskPlayerType = CoopTaskPlayerType.PLAYER_ONE)
    {
        this.id = id;
        this.taskId = taskId;
        this.timeInSeconds = timeInSeconds;
        this.taskName = taskName;
        this.taskPlayerType = taskPlayerType;
    }

    public TaskTimeData ToData()
    {
        return new TaskTimeData
        (
            id,
            null,
            taskId,
            timeInSeconds
        );
    }

    public static TaskTimeDto FromData(TaskTimeData data)
    {
        return new TaskTimeDto
        (
            data._id,
            data.taskId,
            data.timeInSeconds,
            null
        );
    }
}