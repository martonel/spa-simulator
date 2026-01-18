using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class AgentAnimatorBridge : MonoBehaviour
{
    public Animator anim;
    NavMeshAgent agent;
    public float speed;
    public bool useAgentMovement = true; // <-- ez az új kapcsoló

    void Start()
    {
        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>();
        }
        agent = GetComponent<NavMeshAgent>();

        // Mi frissítjük a pozíciót az OnAnimatorMove-ban
        agent.updatePosition = false;
        agent.updateRotation = true;
        anim.SetFloat("MotionSpeed", 1);

    }

    void Update()
    {
        if (useAgentMovement)
        {
            // Kiszámoljuk az aktuális sebességet (csak vízszintes síkban)
            Vector3 velocity = agent.velocity;
            velocity.y = 0;

            speed = velocity.magnitude;

            // MotionSpeed paraméterbe írjuk
            anim.SetFloat("Speed", speed);

            // Ha akarod, ide tehetsz anim.SetFloat("Speed", speed) is, 
            // de a blend-tree-hez a MotionSpeed a fontos
        }
    }

    void OnAnimatorMove()
    {
        // A karakter pozícióját az agent nextPosition-hez igazítjuk
        //Debug.Log(agent);
        if (useAgentMovement && agent != null)
        {
            transform.position = agent.nextPosition;
        }
        else
        {
            // Root Motion vezérli a mozgást
            if (anim.applyRootMotion)
            {
                transform.position += anim.deltaPosition;
                transform.rotation *= anim.deltaRotation;
            }
        }
    }
}