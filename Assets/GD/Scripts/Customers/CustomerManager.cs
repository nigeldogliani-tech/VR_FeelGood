using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CustomerManager : MonoBehaviour
{
    [Header("Son d'arrivée des clients")]
    [SerializeField] private AudioSource arrivalAudioSource;
    [SerializeField] private AudioClip arrivalSound;
    [Header("Customer Settings")]
    [SerializeField] private GameObject customerPrefab;

    [Header("Daily Customer Settings")]// au début de la journée alea choisit nb total clients entre ces deux nb
    [SerializeField] private int minCustomers = 5;
    [SerializeField] private int maxCustomers = 12;
    [SerializeField] private float spawnCheckInterval = 0.25f;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float firstCustomerDelay = 5f;

    [Header("Managers")]
    [SerializeField] private DrinkSelector drinkSelector;
    [SerializeField] private SpawnPointManager spawnPointManager;
    [SerializeField] private CustomerTableSpawnManager tableSpawnManager;

    [Header("Customer Limit")]
    [SerializeField] private int maxActiveCustomers = 1;


    private List<Customer> activeCustomers = new List<Customer>();
    public ArmoireTasses armoire;
    private int totalCustomersToday;
    private int spawnedCustomers;
    private int nextOrderID = 1;

    private bool dayActive;
    public bool IsDayComplete => spawnedCustomers >= totalCustomersToday && activeCustomers.Count == 0;

    private void Awake()
    {
        if (drinkSelector == null)
        {
            Debug.LogError("DrinkSelector  po assigné");
        }

        if (spawnPointManager == null)
        {
            Debug.LogError("spawnPointManager po assigné ");
        }

        if (tableSpawnManager == null)
        {
            Debug.LogError("CustomerTableSpawnManager non assigné !");
        }
    }
    public void StartDay()
    {
        if (dayActive)
        {
            return;
        }

        if (drinkSelector == null || spawnPointManager == null)
        {
            Debug.LogError("managers po la");
            return;
        }

        if (customerPrefab == null)
        {
            Debug.LogError("custoprefab po assigné");
            return;
        }

        dayActive = true;

        totalCustomersToday = Random.Range(minCustomers,maxCustomers + 1);
        // Le stock reprend le tirage du jour.
        if (armoire) armoire.Remplir(totalCustomersToday);
        spawnedCustomers = 0;
        drinkSelector.ResetSelector();
        Debug.Log("Nb clients 2day : " + totalCustomersToday);

        StartCoroutine(SpawnCustomersRoutine());
    }

    public void EndDay()
    {
        dayActive = false;

        StopAllCoroutines();

        Debug.Log("Fin de journée : arrêt des apparitions de clients.");
    }
    private IEnumerator SpawnCustomersRoutine()
    {
        yield return new WaitForSeconds(firstCustomerDelay);// Attend avant de faire arriver le premier client

        while (spawnedCustomers < totalCustomersToday && dayActive)
        {
            if (activeCustomers.Count < maxActiveCustomers &&
                spawnPointManager.GetFreeSpawnPoint() != -1)
            {
                TrySpawnCustomer();
                yield return new WaitForSeconds(spawnInterval);// Attend avant la prochaine apparition
            }
            else
            {
                yield return new WaitForSeconds(spawnCheckInterval);
            }
        }
        Debug.Log("Tous les clients prévus ont été créés.");
    }

    public void ShowWrongDrinkFeedback()
    {
        foreach (Customer customer in activeCustomers)
        {
            if (customer == null)
            {
                continue;
            }

            CustomerInteraction interaction = customer.GetComponent<CustomerInteraction>();

            if (interaction != null)
            {
                interaction.ShowWrongDrinkFeedback();
            }
        }
    }
    private void TrySpawnCustomer()//svp apparaissez
    {

        if(customerPrefab == null)
        {
            Debug.LogWarning("Customer Prefab non assigné !");
            return;
        }
        
        int availablePoint = spawnPointManager.GetFreeSpawnPoint();//sp dispo
        if (availablePoint == -1)// po spawnppint dispo
        {
            return;
        }
        
        Transform spawnPoint = spawnPointManager.GetSpawnPoint(availablePoint);
        if (spawnPoint == null)
        {
            return;
        }
        
        string randomDrink = drinkSelector.ChooseRandomDrink();// alea boisson
        if (randomDrink == null)
        {
            return;
        }

        if (!spawnPointManager.OccupySpawnPoint(availablePoint))
        {
            return;
        }

        GameObject newCustomer = Instantiate(customerPrefab, spawnPoint.position, spawnPoint.rotation);//instance prefab au sp
        if (arrivalAudioSource != null && arrivalSound != null)
        {
            arrivalAudioSource.PlayOneShot(arrivalSound);
        }
        Customer customer = newCustomer.GetComponent<Customer>();//et ici c'est son script
        if (customer == null)
        {
            Debug.LogError("Prefab n'a pas de script Customer");
            spawnPointManager.ReleaseSpawnPoint(availablePoint);
            Destroy(newCustomer);
            return;
        }

        string orderID = "ORDER_" + nextOrderID;//toujours l'id des commandes , chacun des clients en a un diff
        nextOrderID++;

        customer.Initialize(randomDrink, orderID, this, availablePoint);
        CustomerInteraction interaction = newCustomer.GetComponent<CustomerInteraction>();
        if (interaction != null)
        {
            interaction.SetDrinkBubble(randomDrink);
        }
        else
        {
            Debug.LogError("custointer po dans prefab");
        }

        drinkSelector.RegisterDrink(randomDrink);
        activeCustomers.Add(customer);
        spawnedCustomers++;
        Debug.Log("Nouveau client : " + orderID + " | Boisson : " + randomDrink);
    }

    public void ReleaseSpawnPoint(int index)
    {
        if(spawnPointManager != null)
        {
            spawnPointManager.ReleaseSpawnPoint(index);
        }
    }
    public void RemoveCustomer(Customer customer)// client enlevé de la liste 
    {
        activeCustomers.Remove(customer);
    }

    public bool TryValidateOrder(string drinkID, GameObject drinkVisual = null)
    {
        foreach (Customer customer in activeCustomers)
        {
            if (customer == null)
                continue;

            if (customer.requestedDrinkID != drinkID)
                continue;

            CustomerInteraction interaction =
                customer.GetComponent<CustomerInteraction>();

            if (interaction == null)
            {
                Debug.LogError("CustomerInteraction manquant !");
                return false;
            }

            if (tableSpawnManager == null)
            {
                Debug.LogError("CustomerTableSpawnManager manquant !");
                return false;
            }

            // Réserve une table avant d'accepter la boisson.
            if (!tableSpawnManager.TryReserveTable(
                out int tableIndex,
                out Transform tablePoint))
            {
                Debug.LogWarning("Aucune table disponible !");
                return false;
            }

            // Transmet les informations au client.
            bool received = interaction.ReceiveDrink(
                drinkVisual,
                tablePoint,
                tableSpawnManager,
                tableIndex
            );

            if (!received)
            {
                // Si la réception échoue, on libère la table.
                tableSpawnManager.ReleaseTable(tableIndex);
                return false;
            }

            Debug.Log(
                "Commande reçue : " + customer.orderID +
                " | Table : " + tableIndex
            );

            return true;
        }

        Debug.Log("Aucun client ne demande cette boisson : " + drinkID);

        return false;
    }
}