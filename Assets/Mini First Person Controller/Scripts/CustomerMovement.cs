using System.Collections;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.AI;
using static QueueManager;
using static Task;

[RequireComponent(typeof(NavMeshAgent))]
public class CustomerMovement : MonoBehaviour
{
    [Header("annyit csinál, hogy megadjuk benne a navmesh merre menjen")]
    private NavMeshAgent agent;
    public Vector3 newDir;
    public Vector3 startDir;
    private QueueManager actualQueueManager;
    public bool isMove = false;
    private bool checkTask = false;
    public PlayerTask playerTask;
    public bool customerInRow = true;
    public bool customerFirstInRow = false;

    [Header("Forgási beállítások")]
    public float rotationSpeed = 5f; // minél nagyobb, annál gyorsabban fordul
    private Quaternion targetRotation;
    private bool isRotating = false;
    public float rotationAngle = 0f;

    private QueueDirection dir;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (startDir != Vector3.zero)
        {
            SetTargetPosition(startDir);
        }
        playerTask = GetComponent<PlayerTask>();
    }


    private void Update()
    {
        float dist = Vector3.Distance(newDir, transform.position);

        if (isMove && dist < 0.3f)
        {
            //Debug.Log("dist " + dist);
            isMove = false;
            /*if (customerFirstInRow)
            {
                customerFirstInRow = false;
            }*/
            if (!customerInRow)
            {
                checkTask = true;
                //customerFirstInRow = true;
                customerInRow = true;
            }

            FaceDirection(dir);
        }
        else if(checkTask)
        {
            //Debug.Log("sor elejére került ");
            //todo jelzés valahova, hogy menjünk-e tovább vagy sem
            playerTask.arriveTask();
            checkTask = false;
        }
    }

    public void SetTargetPosition(Vector3 pos)
    {
        newDir = pos;
        //Debug.Log("new dir : " + pos);
        agent.destination = pos;
        isMove = true;
    }

    public void SetActualQueueManager(QueueManager queueManager)
    {
        actualQueueManager = queueManager;
    }

    public void SetCustomerInRow()
    {
        customerInRow = false;
    }

    public QueueManager GetQueueManager()
    {
        return actualQueueManager;
    }


    public void FaceDirection(QueueDirection facing)
    {
        // Itt határozzuk meg, merre nézzen
        Vector3 direction = Vector3.zero;

        switch (facing)
        {
            case QueueDirection.Forward:
                direction = Vector3.back;
                break;
            case QueueDirection.Back:
                direction = Vector3.forward;
                break;
            case QueueDirection.Left:
                direction = Vector3.right;
                break;
            case QueueDirection.Right:
                direction = Vector3.left;
                break;
        }

        // Átváltjuk cél iránnyá (forgatás célja)
        if (direction != Vector3.zero)
        {
            agent.updateRotation = false;
            targetRotation = Quaternion.LookRotation(direction, Vector3.up);
            StopAllCoroutines(); // ha épp forgott, újraindítjuk
            StartCoroutine(RotateToTarget());
        }
    }
    private IEnumerator RotateToTarget()
    {
        isRotating = true;
        rotationAngle = Quaternion.Angle(transform.rotation, targetRotation);
        while (rotationAngle > 0.2f)
        {
            rotationAngle = Quaternion.Angle(transform.rotation, targetRotation);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                Time.deltaTime * rotationSpeed
            );
            yield return null;
        }
        Debug.Log("rotation Completed");
        transform.rotation = targetRotation; // pontosan beállítjuk
        isRotating = false;
        agent.updateRotation = true;

    }

    public bool checkRotating()
    {
        return !isRotating;
    }

    public void SetFacing(QueueDirection facingDir)
    {
        dir = facingDir;
    }
}