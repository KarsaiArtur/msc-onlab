using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FeedableAnimal : MonoBehaviour
{
    void Awake()
    {
        var feedableAnimal = Instantiate((GameObject)TutorialManager_old.instance.currentTutorialItemProperties["feedableAnimalPrefab"], transform.position, transform.rotation);
        feedableAnimal.transform.SetParent(transform);
    }
}
