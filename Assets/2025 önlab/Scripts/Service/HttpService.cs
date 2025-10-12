using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

public class HttpService
{
    static private HttpService instance;
    static public HttpService Instance
    {
        get
        {
            instance ??= new HttpService();
            return instance;
        }
    }

    public List<IHTutorial> LoadTutorialTitlesFromJson(string fileName)
    {
        string path = Path.Combine(Application.dataPath, $"JSON/{fileName}.json");

        if (File.Exists(path))
        {
            using (StreamReader r = new StreamReader(path))
            {
                string json = r.ReadToEnd();
                var getTutorials = JsonConvert.DeserializeObject<GetTutorials>(json);
                return getTutorials.tutorials;
            }
        }
        else
        {
            throw new FileNotFoundException("A json fájl nem található!", path);
        }
    }

    public IHTutorial LoadTutorialFromJsonById(string id)
    {
        string path = Path.Combine(Application.dataPath, $"JSON/tutorial-{id}.json");

        if (File.Exists(path))
        {
            using (StreamReader r = new StreamReader(path))
            {
                string json = r.ReadToEnd();
                var tutorial = JsonConvert.DeserializeObject<IHTutorial>(json);
                TutorialEditorManager.Instance.LoadTutorial(tutorial);
                return tutorial;
            }
        }
        else
        {
            throw new FileNotFoundException("A json fájl nem található!", path);
        }
    }

    public void SaveTutorial()
    {
        var currentTutorial = TutorialEditorManager.Instance.SaveTutorial();
        string path = Path.Combine(Application.dataPath, $"JSON/tutorial{currentTutorial.id}.json");

        using (StreamWriter r = new StreamWriter(path))
        {
            string json = JsonConvert.SerializeObject(currentTutorial);
            r.Write(json);
        }
    }
}
