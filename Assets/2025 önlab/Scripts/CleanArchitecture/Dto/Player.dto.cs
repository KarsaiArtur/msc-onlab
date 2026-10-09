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

    public static PlayerDto FromData(CachedUserData data)
    {
        if (data == null)
        {
            return null;
        }
        
        return new PlayerDto(data._id, data.name);
    }

    public static CachedUserData ToData(PlayerDto data)
    {
        return new CachedUserData(data._id, data.name);
    }
}