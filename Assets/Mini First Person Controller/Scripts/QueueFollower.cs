using UnityEngine;
using UnityEngine.AI;
using static Task;

public class QueueFollower : MonoBehaviour
{
    public Transform finalTarget;        // az eredeti célpont (pl. szék, ajtó)
    public GameObject leader;         // aki előttem van a sorban
    public float spacing = 3.0f;         // távolság az előző mögött

    private NavMeshAgent agent;

    public int n = 0;

    [Tooltip("Forgási sebesség fokban / másodperc")]
    public float rotationSpeed = 180f;
    private bool shouldRotate = false;
    private Quaternion targetRotation;
    public Facing faceDirection = Facing.Front;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        int childCount = this.transform.parent.childCount;
        if (childCount > 1)
        {
            leader = this.transform.parent.GetChild(childCount - 2).gameObject;
        }
    }

    void Update()
    {
        if (leader != null)
        {
            // Ha van előtted valaki → állj mögé
            Vector3 behind = leader.transform.position - leader.transform.forward * spacing;

            if(n == 1)
            {
                Debug.Log("spacing " + behind +  " - " + Vector3.Distance(leader.transform.position, finalTarget.position));
            }
            // Ha az előtted lévő már közel van a végcélhoz, te is előrébb léphetsz
            if (Vector3.Distance(leader.transform.position, finalTarget.position) < 0.5f)
            {
                agent.destination = finalTarget.position;
                //shouldRotate = true;
            }
            else
            {
                agent.destination = behind;
                //shouldRotate = true;
            }
        }
        else
        {
            // Nincs előtted senki → te vagy a sor eleje
            agent.destination = finalTarget.position;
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
            }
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
        Debug.Log("dir" + dir);
        return Quaternion.LookRotation(dir, Vector3.up);
    }

}