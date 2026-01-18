using UnityEngine;

public class CabinTurnPointSet : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "customer")
        {
            other.GetComponent<CustomerToPos>().SetPos(this.gameObject.transform.position);
        }
    }
}
