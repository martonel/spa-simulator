using System.Collections;
using UnityEngine;

public class AnimAfterRotate : MonoBehaviour
{
    private CustomerMovement customerMovement;
    public string animationName = "";

    private void Update()
    {
        if (customerMovement != null)
        {
           // Debug.Log(customerMovement.checkRotating());
            if (customerMovement.checkRotating())
            {
                //customerMovement.gameObject.GetComponent<Animator>().applyRootMotion = false;
                customerMovement.gameObject.GetComponent<Animator>().Play(animationName);
                customerMovement = null;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "customer")
        {
            Debug.Log("start delay");
            StartCoroutine(DelayAction(other.gameObject));
        }   
    }

    IEnumerator DelayAction(GameObject customer)
    {
        yield return new WaitForSeconds(0.5f);
        Debug.Log("delayed");

        customerMovement = customer.GetComponent<CustomerMovement>();
    }
}
