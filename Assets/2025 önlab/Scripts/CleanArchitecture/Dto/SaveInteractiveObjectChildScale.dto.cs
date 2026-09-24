public class SaveInteractiveObjectChildScaleDto : IData
{
    public string id;
    string IData.id => id;
    public bool isTargetArea;
    public Vector3Data position;
    public Vector3Data rotation;
    public Vector3Data childScale;

    public SaveInteractiveObjectChildScaleDto() {}

    public SaveInteractiveObjectChildScaleDto(string id, bool isTargetArea, Vector3Data position, Vector3Data rotation, Vector3Data childScale)
    {
        this.id = id;
        this.isTargetArea = isTargetArea;
        this.position = position;
        this.rotation = rotation;
        this.childScale = childScale;
    }
}
