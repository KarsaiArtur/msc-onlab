[System.Serializable]
public class PlayerDto : IData
{
    public string _id;
    public string name;

    public string id => _id;

    public PlayerDto(string id, string name)
    {
        _id = id;
        this.name = name;
    }

    public PlayerDto() { }
}