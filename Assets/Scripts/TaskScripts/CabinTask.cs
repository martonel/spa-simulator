using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CabinTask : MonoBehaviour
{

    public QueueManager queueManager;
    public Animator anim;
    public Transform cabinTransform;
    public GameObject changedClothes;
    public GameObject customer;
    //public GameObject endPoint;
    public QueueDirection direction = QueueDirection.Left;
    public bool isStarted = false;
    private List<GameObject> completedCustomers = new List<GameObject>();
    // Update is called once per frame

    private void Start()
    {
        queueManager = GetComponent<QueueManager>();
    }
    void Update()
    {
    }

    private void OnTriggerEnter(Collider collision)
    {
        Debug.Log("hozzáért" + collision.tag);
        if (collision.tag == "customer")
        {
            if (queueManager != null)
            {
                if(queueManager.customers.Count != 0)
                {
                    Debug.Log(" ac " + queueManager.customers[0].gameObject.GetEntityId());
                    Debug.Log("col " + collision.gameObject.GetEntityId());

                    if (queueManager.customers[0].gameObject.GetEntityId() == collision.gameObject.GetEntityId())
                    {
                        Debug.Log("ugyanaz az id");
                        if (isStarted)
                        {
                            Debug.Log("végzett");
                            //todo tovább küldeni
                            isStarted = false;
                            //StartCoroutine(DelayAction(customer));

                        }
                        else if(!completedCustomers.Contains(customer.gameObject))
                        {
                            completedCustomers.Add(collision.gameObject);
                            Debug.Log("beindul");
                            isStarted = true;
                            customer = collision.gameObject;
                            StartCoroutine(WaitForClothesChange(3f));
                        
                        }
                    }
                }
            } 
        }
    }

    IEnumerator DelayAction(GameObject customer)
    {
        //Wait for the specified delay time before continuing.
        yield return new WaitForSeconds(1.3f);
        customer.GetComponent<PlayerTask>().taskCompleted();
        customer = null;


        //Do the action after the delay time has finished.
    }
    IEnumerator WaitForClothesChange(float duration)
    {
        // waits here
        yield return new WaitForSeconds(1.5f);

        //
        //customer.GetComponent<Animator>().SetTrigger("open");
        //customer.GetComponent<Animator>().applyRootMotion = true;
        customer.GetComponent<Animator>().Play("OpenDoorOutwards");
        //yield return new WaitForSeconds(0.3f);
        anim.SetTrigger("open");
        yield return new WaitForSeconds(2f);

        CustomerMovement customerMovement = customer.GetComponent<CustomerMovement>();

        //customerMovement.SetTargetPosition(cabinTransform.position);
        //customerMovement.SetFacing(direction);


        yield return new WaitForSeconds(3.75f);
        anim.SetTrigger("open");
        customer.GetComponent<ClothesChange>().ChangeClothes();
        yield return new WaitForSeconds(2f);
        customer.GetComponent<CustomerMovement>().SetTargetPosition(this.transform.position);
        
    }



}
