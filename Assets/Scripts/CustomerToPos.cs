using UnityEngine;

public class CustomerToPos : MonoBehaviour
{
    private Vector3 pos = Vector3.zero;
    public void SetToPos()
    {
        if (pos != Vector3.zero) {
            Debug.Log("átált a pos");
            this.transform.position = pos;
        }
    }

    public void SetPos(Vector3 position)
    {
        pos = position;
    }


}
