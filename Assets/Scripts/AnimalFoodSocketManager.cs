using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class AnimalFoodSocketManager : TutorialTask
{
    private List<AnimalFoodSocket> sockets;

    void Start()
    {
        sockets = GetComponentsInChildren<AnimalFoodSocket>().ToList();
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
