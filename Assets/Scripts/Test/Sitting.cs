using UnityEngine;
using UnityEngine.InputSystem;

public class Sitting : MonoBehaviour
{
    public string animName = "";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.M))
        {
            GetComponent<Animator>().applyRootMotion = true;
            GetComponent<Animator>().Play(animName);
        }
    }
}
