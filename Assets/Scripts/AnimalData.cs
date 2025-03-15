using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;


[Serializable]
public class AnimalData
{
    public string name;
    public List<InfoButtonData> infoButtons;

    static public void LoadJson()
    {
        string path = Path.Combine(Application.dataPath, "JSON/monkey.json");
        
        if (File.Exists(path))
        {
            using (StreamReader r = new StreamReader(path))
            {
                string json = r.ReadToEnd();
                AnimalData animal = JsonConvert.DeserializeObject<AnimalData>(json);
            }
        }
    }
}

[Serializable]
public class Offset
{
    public float x;
    public float y;
    public float z;
}

[Serializable]
public class InfoButtonData
{
    public Offset offset;
    //public Direction direction;
    public string color;
    public string textColor;
    public string text;
}