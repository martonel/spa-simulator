using UnityEngine;
using UnityEngine.AI;

public class EndOfAnim : StateMachineBehaviour
{
    public bool isStartAnim = true;
    public bool isEndAnim = true;
    public bool enableRootMotionOnEnter = true;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (isStartAnim)
        {
            //Debug.Log("beállít");
            animator.gameObject.GetComponent<AgentAnimatorBridge>().useAgentMovement = false;
            //animator.gameObject.GetComponent<AgentAnimatorBridge>().SetRootMotionEnabled(enableRootMotionOnEnter);

            animator.applyRootMotion = true;
            animator.gameObject.GetComponent<NavMeshAgent>().isStopped = true;
        }
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (isEndAnim)
        {
            Debug.Log("beállít2");
            animator.gameObject.GetComponent<NavMeshAgent>().isStopped = false;
            animator.gameObject.GetComponent<AgentAnimatorBridge>().useAgentMovement = true;
            animator.applyRootMotion = false;
            //animator.gameObject.GetComponent<AgentAnimatorBridge>().SetRootMotionEnabled(false);
            animator.gameObject.GetComponent<PlayerTask>().arriveTask();
            animator.gameObject.GetComponent<PlayerTask>().taskCompleted();


        }
    }
}
