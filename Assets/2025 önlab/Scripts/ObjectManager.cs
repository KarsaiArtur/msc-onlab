using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectManager : MonoBehaviour
{
    List<TutorialObject> tutorialObjects;
    List<TargetArea> targetAreas;
    [SerializeField] List<TutorialObject> tutorialObjectPrefabs;
    [SerializeField] public TargetArea targetAreaPrefab;
    List<IHTutorialObject> IHTutorialObjects;
    static private ObjectManager instance;
    static public ObjectManager Instance
    {
        get
        {
            return instance;
        }
    }

    public void AddObject(TutorialObject tutorialObject)
    {
        tutorialObjects ??= new List<TutorialObject>();
        tutorialObjects.Add(tutorialObject);
    }

    public void DestroyObject(TutorialObject tutorialObject)
    {
        tutorialObjects.Remove(tutorialObject);
        Destroy(tutorialObject.gameObject);
    }

    public void AddTargetArea(TargetArea targetArea)
    {
        targetAreas ??= new List<TargetArea>();
        targetAreas.Add(targetArea);
    }

    public void DestroyTargetArea(TargetArea targetArea)
    {
        targetAreas.Remove(targetArea);
        Destroy(targetArea.gameObject);
    }

    public List<TargetArea> GetAllTargetAreas()
    {
        return targetAreas;
    }

    public List<IHTutorialObject> GetAllTutorialObjects()
    {
        return IHTutorialObjects;
    }

    public List<IHTutorialObject> GetAllPlacedObjects()
    {
        return tutorialObjects.ConvertAll(t => new IHTutorialObject { tutorialObject = t });
    }

    public void TurnOfAll(TutorialObject tutorialObject = null)
    {
        foreach (var obj in tutorialObjects)
        {
            if (obj != tutorialObject)
            {
                //obj.TurnOffCollider();
            }
        }
    }

    private void Start()
    {
        instance = this;
        tutorialObjects ??= new();

        IHTutorialObjects = tutorialObjectPrefabs.ConvertAll(t => new IHTutorialObject { tutorialObject = t });
    }
}
