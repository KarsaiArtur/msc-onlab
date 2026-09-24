public class InteractiveObjectDto : IData
{
    public string id;
    string IData.id => id;
    public bool isTargetArea;

    public InteractiveObjectDto() {}

    public InteractiveObjectDto(string id, bool isTargetArea)
    {
        this.id = id;
        this.isTargetArea = isTargetArea;
    }
}
