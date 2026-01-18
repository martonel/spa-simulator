using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class StringListPair
{
    public bool beforeTaskCompleted;
    public string key;
    public List<string> values = new List<string>();
    private StringListPair stringListPair;

    public StringListPair(StringListPair stringListPair)
    {
        this.stringListPair = stringListPair;
    }
}

[System.Serializable]
public class taskPoints
{
    public Transform[] taskPointList;
}



[System.Serializable]
public class task
{
    public taskPoints[] taskPoints;
    //ugyanannyinak kell lennie, mint ahány pont van
    public bool[] taskCheck;
    //milyen animáció játszódjon, ha az adott ponthoz érünk
    public StringListPair[] taskAnimNames;
    public bool[] autoTasks;

    public task(task other)
    {
        if (other.taskPoints != null)
        {
            taskPoints = new taskPoints[other.taskPoints.Length];
            for (int i = 0; i < other.taskPoints.Length; i++)
            {
                // Ha taskPoints egy egyszerû struct vagy serializable osztály, klónozd is
                // feltételezzük itt, hogy taskPoints is rendelkezik másoló konstruktorral vagy értékként használható:
                taskPoints[i] = other.taskPoints[i]; // ha érték típus vagy másolható
            }
        }

        if (other.taskCheck != null)
            taskCheck = (bool[])other.taskCheck.Clone();

        if (other.autoTasks != null)
            autoTasks = (bool[])other.autoTasks.Clone();

        if (other.taskAnimNames != null)
        {
            taskAnimNames = new StringListPair[other.taskAnimNames.Length];
            for (int i = 0; i < other.taskAnimNames.Length; i++)
                taskAnimNames[i] = new StringListPair(other.taskAnimNames[i]);
        }
    }

}



public class TaskManager : MonoBehaviour
{
    [Header("task")]
    public task[] tasks;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //tNumber-t az elején határozzuk meg és fix marad
    public void TaskCompleted(int tNumber, int taskNumber) {
        tasks[tNumber].taskCheck[taskNumber] = true;
    }

    public Transform GetActualTaskPoint(int tNumber,int taskPointNumber,int taskPoint)
    {
        return tasks[tNumber].taskPoints[taskPointNumber].taskPointList[taskPoint];
    }

    public bool[] GetAutoTasks(int tNumber)
    {
        return tasks[tNumber].autoTasks;
    }
}
