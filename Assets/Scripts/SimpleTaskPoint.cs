using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleTaskPoint : MonoBehaviour
{
    public List<GameObject> customers = new List<GameObject>();

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "customer")
        {
            if (customers.Contains(other.gameObject))
            {
                Debug.Log("customer in tank remove");
                customers.Remove(other.gameObject);
            }
            else
            {
                Debug.Log("customer in tank Completed");
                customers.Add(other.gameObject);
                other.GetComponent<PlayerTask>().taskCompleted();
            }
         
        }        
    }
}
