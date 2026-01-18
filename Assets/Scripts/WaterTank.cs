using System.Collections.Generic;
using UnityEngine;

public class WaterTank : MonoBehaviour
{
    List<GameObject> customers = new List<GameObject>();
    public bool fowardToTheTank = true;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "customer")
        {
            if (fowardToTheTank)
            {
                if (customers.Contains(other.gameObject))
                {
                    customers.Remove(other.gameObject);
                }
                else
                {
                    customers.Add(other.gameObject);
                    other.gameObject.GetComponent<Animator>().SetTrigger("stairs");
                }
            }
            else
            {
                if (customers.Contains(other.gameObject))
                {
                    customers.Remove(other.gameObject);
                    other.gameObject.GetComponent<Animator>().SetTrigger("stairs");
                }
                else
                {
                    customers.Add(other.gameObject);
                }
            }
        }
    }
}
