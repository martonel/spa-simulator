using UnityEngine;

public class QueueController : MonoBehaviour
{
    public QueueManager queueManager;

    public TaskManager taskManager;
    public KeyCode key;
    public int taskPointNum = 0;

    void Update()
    {
        if (Input.GetKeyDown(key))
        {
            //Debug.Log(key.ToString());
            //taskManager.tasks[0].taskCheck[taskPointNum] = true;
            int n = taskPointQueueLenghtCheck(taskPointNum);
            queueManager.AdvanceQueue(taskManager.tasks[0].taskPoints[taskPointNum].taskPointList[n].gameObject);
        }
    }

    private int taskPointQueueLenghtCheck(int taskPoint)
    {
        int minNum = 9999;
        int shortestQueueNumber = 0;
        for (int i = 0; i < taskManager.tasks[0].taskPoints[taskPoint].taskPointList.Length; i++)
        {
            Transform taskPointTransform = taskManager.tasks[0].taskPoints[taskPoint].taskPointList[i];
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
}