using UnityEngine;
using System.Collections.Generic;


public enum QueueDirection
{
    Forward,
    Back,
    Left,
    Right
}

public class QueueManager : MonoBehaviour
{
    public QueueDirection direction = QueueDirection.Back;
    public float spacing = 1.5f;

    public List<Vector3> queuePositions = new List<Vector3>();
    public List<CustomerMovement> customers = new List<CustomerMovement>();


    // Létrehozza az új slotot és regisztrálja a customer-t

    public Vector3 RegisterNewCustomer(CustomerMovement cm)
    {
        Vector3 newPos;

        if (queuePositions.Count == 0)
        {
            Debug.Log("first customer");
            newPos = transform.position; // a sor eleje a target pozíciója
            //elsõ beállítása
            cm.SetCustomerInRow();
        }
        else
        {
            newPos = queuePositions[queuePositions.Count - 1] + GetDirectionVector() * spacing;
        }

        queuePositions.Add(newPos);
        customers.Add(cm);

        // azonnal beállítjuk az ügyfél célját a megfelelõ slotra
        cm.SetTargetPosition(newPos);
        cm.SetFacing(direction);

        return newPos;
    }

    // Elõrehalad a soron: az elsõ elmegy exitPosition-re, a többiek elõrébb állnak, az utolsó slot törlõdik
    public void AdvanceQueue(GameObject nextTaskPosObj)
    {
        if (customers.Count == 0) return;

        // Elsõ kilép
        CustomerMovement first = customers[0];
        customers.RemoveAt(0);

        // Eltávolítjuk az elsõ slotot (mivel az elõtte lévõ már elvándorolt)
        if (queuePositions.Count > 0)
            queuePositions.RemoveAt(queuePositions.Count-1);

        // Küldjük az elsõt az exitre
        
        first.SetTargetPosition(nextTaskPosObj.transform.position);
        first.SetActualQueueManager(nextTaskPosObj.GetComponent<QueueManager>());
        //todo beállítjuk a sort a taskPos-on, regisztráljuk a customert
        nextTaskPosObj.GetComponent<QueueManager>().RegisterNewCustomer(first);
        //first.SetFacing(nextTaskPosObj.GetComponent<QueueManager>().direction);


        // Frissítjük a megmaradt ügyfelek céljait az új slotok szerint
        int count = Mathf.Min(customers.Count, queuePositions.Count);
        //Debug.Log(count);
        for (int i = 0; i < count; i++)
        {
            if(i == 0)
            {
                customers[i].SetCustomerInRow();

            }
            customers[i].SetTargetPosition(queuePositions[i]);
            //Debug.Log(i + " - " + queuePositions[i]);
        }

        // Ha valamilyen okból több customer van, mint slot (nem szokványos),
        // az extra customer-eket a legutolsó slotra küldjük
        for (int i = queuePositions.Count; i < customers.Count; i++)
        {
            customers[i].SetTargetPosition(queuePositions[queuePositions.Count - 1]);
        }
    }

    private Vector3 GetDirectionVector()
    {
        switch (direction)
        {
            case QueueDirection.Left: return transform.right * -1f;
            case QueueDirection.Right: return transform.right;
            case QueueDirection.Forward: return transform.forward;
            case QueueDirection.Back: return transform.forward * -1f;
            default: return Vector3.back;
        }
    }

    public int GetCustomersNumber()
    {
        return customers.Count;
    }
}