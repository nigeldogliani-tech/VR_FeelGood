using UnityEngine;

public class Customer : MonoBehaviour
{
    [Header("Customer Order")]
    public string orderID;
    public string requestedDrinkID;

    private CustomerManager customerManager;
    private int spawnPointIndex = -1;

    public void Initialize(
        string drinkID,
        string newOrderID,
        CustomerManager manager,
        int pointIndex)
    {
        requestedDrinkID = drinkID;
        orderID = newOrderID;
        customerManager = manager;
        spawnPointIndex = pointIndex;
    }

    public void ReleaseWaitingSpawnPoint()
    {
        if (spawnPointIndex < 0)
            return;

        if (customerManager != null)
        {
            customerManager.ReleaseSpawnPoint(spawnPointIndex);
        }

        spawnPointIndex = -1;
    }

    public void CompleteOrder()
    {
        Debug.Log("Client servi : " + orderID);

        // Sécurité : libère le point initial s'il est encore occupé.
        ReleaseWaitingSpawnPoint();

        if (customerManager != null)
        {
            customerManager.RemoveCustomer(this);
        }

        Destroy(gameObject);
    }
}
