using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using static Task;

[System.Serializable]
public class Task
{
    public string TaskName;
    public bool taskCompletedRequirement = false;
    public GameObject taskDestination;
    public string startAnim;
    public string stopAnim;
    public enum Facing
    {
        Left,
        Right,
        Front,
        Back
    }
    public Facing faceDirection = Facing.Front;
}

public class CharacterTask1 : MonoBehaviour
{
    public List<string> taskNames;

    public List<Task> tasks;

    private Animator anim;
    private bool isWalking = false;
    private bool isLastTask = false;
    public string stopAnim;
    private string oldStopAnim;
    private bool arrived = false;
    NavMeshAgent m_Agent;

    private Facing faceDirection;

    public GameObject computer;



    [Tooltip("Forgási sebesség fokban / másodperc")]
    public float rotationSpeed = 180f;
    private bool shouldRotate = false;
    private Quaternion targetRotation;
    void Start()
    {
        anim = GetComponent<Animator>();
        m_Agent = GetComponent<NavMeshAgent>();
        m_Agent.destination = tasks[0].taskDestination.transform.position;
        stopAnim = tasks[0].stopAnim;
        faceDirection = tasks[0].faceDirection;
        tasks.RemoveAt(0);
    }

    private void Update()
    {
        if (!m_Agent.pathPending && !arrived)

        {
            if (m_Agent.remainingDistance <= m_Agent.stoppingDistance)
            {
                if (!m_Agent.hasPath || m_Agent.velocity.sqrMagnitude == 0f)
                {
                    if (isLastTask)
                    {
                        Destroy(this.gameObject);
                    }
                    if (tasks[0].taskCompletedRequirement)
                    {
                        MoveToNextPosition();
                    }
                    else
                    {
                        //anim.GetFloat("MotionSpeed") = 0f;
                        if (stopAnim != null && stopAnim != "")
                        {
                            //anim.SetBool(stopAnim,true);
                            oldStopAnim = stopAnim;
                        }

                        if (!shouldRotate)
                        {
                            // kiszámoljuk a célt, amikor megérkezett
                            targetRotation = GetTargetRotation();
                            shouldRotate = true;
                        }
                        if(computer != null)
                        {
                            //computer.GetComponent<Animator>().Play("Pay");
                            computer.GetComponent<Button>().onClick.AddListener(() => MoveToNextPosition());
                        }
                        arrived = true;
                    }
                    stopAnim = tasks[0].stopAnim;
                }
            }
        }

        // ha éppen forognia kell, interpoláljunk
        if (shouldRotate)
        {
            //Debug.Log("rotate");
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

            // ha elég közel van, tekintsük késznek
            if (Quaternion.Angle(transform.rotation, targetRotation) < 0.5f)
            {
                transform.rotation = targetRotation;
                shouldRotate = false;
                //anim.SetBool(oldStopAnim, false);
            }
        }
    }

    public void SetTaskCompleted()
    {
        tasks[0].taskCompletedRequirement = true;
        MoveToNextPosition();
    }
    void MoveToNextPosition()
    {
        m_Agent.destination = tasks[0].taskDestination.transform.position;
        if(tasks.Count == 1)
        {
            isLastTask = true;
        }
        else
        {
            tasks.RemoveAt(0);
        }
        arrived = false;
        if (computer != null)
        {
            computer.GetComponent<Button>().onClick.RemoveAllListeners();
            computer = null;
        }

    }


    private Quaternion GetTargetRotation()
    {
        Vector3 dir = Vector3.forward;

        switch (faceDirection)
        {
            case Facing.Left: dir = Vector3.left; break;
            case Facing.Right: dir = Vector3.right; break;
            case Facing.Front: dir = Vector3.forward; break;
            case Facing.Back: dir = Vector3.back; break;
        }

        return Quaternion.LookRotation(dir, Vector3.up);
    }
}
