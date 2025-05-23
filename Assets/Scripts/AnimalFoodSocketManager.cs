using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class AnimalFoodSocketManager : TutorialTask
{
    [SerializeField] List<GameObject> feeadableAnimals;
    private List<AnimalFoodSocket> sockets = new();

    void Start()
    {
        foreach (var animal in feeadableAnimals)
        {
            var animalFoodSocket = animal.GetComponentInChildren<AnimalFoodSocket>();
            if (animalFoodSocket != null)
            {
                sockets.Add(animalFoodSocket);
            }
        }
        goal = sockets.Count;
    }

    void Update()
    {
        if (completed || sockets.Count == 0)
            return;

        int prog = 0;

        foreach (AnimalFoodSocket socket in sockets)
        {
            if (socket.isCorrect)
            {
                prog++;
            }
        }

        if (progression != prog)
        {
            progression = prog;
            RaiseChange();
        }

        if (progression == goal)
        {
            TaskCompleted();
        }
    }
}
