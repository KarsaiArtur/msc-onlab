using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;


[Serializable]
public class AnimalData
{
    public string name;
    public List<InfoButtonData> infoButtons;
    public List<InteractionButtonData> interactionButtons;

    static public AnimalData LoadJson(string itemName)
    {
        string path = Path.Combine(Application.dataPath, $"JSON/{itemName}.json");
        
        if (File.Exists(path))
        {
            using (StreamReader r = new StreamReader(path))
            {
                string json = r.ReadToEnd();
                return JsonConvert.DeserializeObject<AnimalData>(json);
            }
        }
        return null;
    }
}

[Serializable]
public class Offset
{
    public float x;
    public float y;
    public float z;
    
    public Offset(){}

    public Offset(Offset newOffset){
        this.x = newOffset.x;
        this.y = newOffset.y;
        this.z = newOffset.z;
    }

    public override string ToString()
    {
        return $"{x}    {y}     {z}";
    }
}

[Serializable]
public class InfoButtonData
{
    public string buttonName;
    public Offset offset;
    public Direction direction;
    public string color;
    public string textColor;
    public string text;
}

[Serializable]
public class InteractionButtonData
{
    public Offset offset;
    public List<Bone> bones;
}


[Serializable]
public class Bone
{
    public string name;
    public Offset rotationOffset;
}