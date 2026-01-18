using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    public GameObject[] customerPrefab;
    public Transform spawnPoint;
    public QueueManager target; // Inspectorban beállítod a target (QueueManager) objektumot

    public int spawnCount = 3;
    public float spawnDelay = 3f;

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        for (int i = 0; i < spawnCount; i++)
        {
            yield return new WaitForSeconds(spawnDelay);

            GameObject newCustomer = Instantiate(customerPrefab[i], spawnPoint.position, Quaternion.identity, transform);
            CustomerMovement cm = newCustomer.GetComponent<CustomerMovement>();
            if (cm == null)
            {
                Debug.LogError("Customer prefabhoz nincs CustomerMovement komponens!");
                continue;
            }

            // REGISZTRÁLÁS a QueueManager-rel — a QueueManager létrehozza a slotot ÉS beállítja a customer célját
            target.RegisterNewCustomer(cm);
        }
    }
}