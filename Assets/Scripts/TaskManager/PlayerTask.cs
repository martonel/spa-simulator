using System.Collections;
using UnityEngine;

public class PlayerTask : MonoBehaviour
{

    private TaskManager taskManager;
    //ha 0, akkor random választ task-ot
    public int taskNumber = 0;
    [Header("actual task number")]
    public int actualTaskNumber = 0;
    public Transform actualTaskPoint;
    public task mainTask;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        taskManager = GameObject.FindGameObjectWithTag("TaskManager").GetComponent<TaskManager>();
        if(taskManager !=null && taskNumber == 0)
        {
            //kiválasztjuk, melyik taskot teljesítse az adot személy random
            int tasksNumbers = taskManager.tasks.Length;
            taskNumber = Random.Range(0, tasksNumbers);
            //taskManager.tasks[taskNumber].taskCheck[actualTaskNumber] = true;
        }
        var original = taskManager.tasks[taskNumber];
        mainTask = new task(original);
        setActualTaskPoint(actualTaskNumber);
    }

    //aktuális task point beállítása
    public void setActualTaskPoint(int taskPoint)
    {
        int maxRandnum = mainTask.taskPoints[taskPoint].taskPointList.Length;
        int randomNum = 0;
        //Debug.Log("maxRandomNum: " + maxRandnum);
        if (maxRandnum > 0)
        {
            //randomNum = Random.Range(0, maxRandnum);
            randomNum = taskPointQueueLenghtCheck(taskPoint);
        }
        actualTaskPoint = mainTask.taskPoints[taskPoint].taskPointList[randomNum];
    }


    //megadja, hogy a kapott taskPointok közül melyiknél van a legrövidebb sor
    private int taskPointQueueLenghtCheck(int taskPoint) {
        int minNum = 9999;
        int shortestQueueNumber = 0;
        for(int i = 0; i < mainTask.taskPoints[taskPoint].taskPointList.Length; i++)
        {
            Transform taskPointTransform = mainTask.taskPoints[taskPoint].taskPointList[i];
            QueueManager queueManager = taskPointTransform.GetComponent<QueueManager>();
            int queueLength = queueManager.GetCustomersNumber();
            if (queueLength < minNum)
            {
                minNum = queueLength;
                shortestQueueNumber = i;
            }
        }
        return shortestQueueNumber;
    
    }

    public void arriveTask()
    {
        actualTaskNumber++;
        Debug.Log("arrive " + mainTask.taskPoints.Length + " - " + actualTaskNumber);
        if (mainTask.taskPoints.Length >= actualTaskNumber)
        {
            setActualTaskPoint(actualTaskNumber-1);
            if (mainTask.autoTasks[actualTaskNumber-1])
            {
                //ide fog jönni az automata (bemegy egy fülkébe, levesz valamit a polcról stb, nem megy egybõl tovább)
                //az adott hely határozza meg lokálba, hogy mi történik
                //GetComponent<CustomerMovement>().GetQueueManager().AdvanceQueue(actualTaskPoint.gameObject);
            }
        }
    }



    public void taskCompleted()
    {
        StartCoroutine(DelayAction());
    }
    IEnumerator DelayAction()
    {
        yield return new WaitForSeconds(1f);
        Debug.Log("elindul");
        GetComponent<CustomerMovement>().GetQueueManager().AdvanceQueue(actualTaskPoint.gameObject);
    }
}
