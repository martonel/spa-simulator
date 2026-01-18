using UnityEngine;
using UnityEngine.InputSystem;

public class AnimTest : MonoBehaviour
{
    public Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            anim.Play("Opening Door Inwards");
        }
        if (Input.GetKeyDown(KeyCode.Y))
        {
            anim.Play("Walking");

        }

    }
}
