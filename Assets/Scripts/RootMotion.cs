using UnityEngine;

public class RootMotion : MonoBehaviour
{
    private Animator anim;
    private Vector3 accumulatedPosition;

    void Start()
    {
        anim = GetComponent<Animator>();
        accumulatedPosition = transform.position;
    }

    void OnAnimatorMove()
    {
        // Root Motion engedélyezése, de kézi alkalmazás
        accumulatedPosition += anim.deltaPosition;
        transform.position = accumulatedPosition;
        transform.rotation *= anim.deltaRotation;
    }
}
