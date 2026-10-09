using System;

[Serializable]
public class CachedUserData
{
    public string _id;
    public string name;

    public CachedUserData(string id, string name)
    {
        this._id = id;
        this.name = name;
    }

    public CachedUserData()
    {
    }
}