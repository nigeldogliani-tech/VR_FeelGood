using UnityEngine;
using System.Collections;

public class CustomerConsumptionController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Customer customer;
    [SerializeField] private CustomerVisualController visualController;
    [SerializeField] private AudioSource consumptionAudioSource;

    private Slot deliverySlot;

    [Header("Consumption Sounds")]
    [SerializeField] private AudioClip[] consumptionSounds;

    [Header("Consumption Duration")]
    [SerializeField] private float minConsumptionTime = 3f;
    [SerializeField] private float maxConsumptionTime = 8f;

    [Tooltip("Durée réelle du clip Drink, en secondes.")]
    [SerializeField] private float drinkAnimationDuration = 2f;

    private InteractableObject servedDrink;
    private CustomerTableSpawnManager tableManager;
    private int reservedTableIndex = -1;

    private bool isConsuming;

    private void Awake()
    {
        // Ce composant est sur un enfant du prefab : on cherche depuis la racine.
        if (customer == null)
            customer = GetComponentInParent<Customer>();

        if (visualController == null && customer != null)
            visualController = customer.GetComponentInChildren<CustomerVisualController>(true);

        if (consumptionAudioSource == null)
            consumptionAudioSource = GetComponent<AudioSource>();
    }

    public bool BeginConsumption(GameObject drinkVisual,Transform tableSpawnPoint, CustomerTableSpawnManager manager, int tableIndex)
    {
        if (isConsuming || drinkVisual == null ||
            tableSpawnPoint == null || manager == null ||
            customer == null || visualController == null)
        {
            return false;
        }

        InteractableObject drink = drinkVisual.GetComponent<InteractableObject>();

        if (drink == null)
        {
            Debug.LogError("La boisson livrée ne possède pas InteractableObject !");
            return false;
        }

        isConsuming = true;
        servedDrink = drink;
        tableManager = manager;
        reservedTableIndex = tableIndex;

        // Vérifie si la tasse provient d'un Delivery Slot.
        deliverySlot = servedDrink.CurrentSlot;

        // Désactive la possibilité de reprendre la tasse.
        servedDrink.interactionLayers = 0;

        // Si la tasse est sur un Delivery Slot, on la retire et on la détruit.
        if (deliverySlot != null)
        {
            deliverySlot.RemoveDeliveredCup(servedDrink);
            servedDrink = null;
        }

        // Libère l'ancien SpawnPoint.
        customer.ReleaseWaitingSpawnPoint();

        // Déplace le client et lance l'animation Drink.
        visualController.MoveToTable(tableSpawnPoint);

        // Lance le son en même temps que l'animation.
        StartCoroutine(ConsumptionRoutine());

        return true;
    }

    private IEnumerator ConsumptionRoutine()
    {
        float consumptionTime = Random.Range(
            minConsumptionTime,
            maxConsumptionTime
        );

        AudioClip selectedSound = null;

        if (consumptionSounds != null &&
            consumptionSounds.Length > 0)
        {
            selectedSound = consumptionSounds[
                Random.Range(0, consumptionSounds.Length)
            ];
        }

        float waitTime = Mathf.Max(
            consumptionTime,
            drinkAnimationDuration
        );

        if (selectedSound != null)
        {
            if (consumptionAudioSource != null)
            {
                consumptionAudioSource.PlayOneShot(selectedSound);

                waitTime = Mathf.Max(
                    waitTime,
                    selectedSound.length
                );
            }
            else
            {
                Debug.LogWarning("AudioSource manquant sur le client !");
            }
        }
        else
        {
            Debug.LogWarning("Aucun son de consommation assigné !");
        }

        Debug.Log(
            "Le client consomme pendant : " + waitTime + " secondes."
        );

        yield return new WaitForSeconds(waitTime);

        FinishConsumption();
    }

    private void FinishConsumption()
    {
        if (visualController != null)
            visualController.StopDrinking();

        // Libération et suppression de la tasse.
        if (servedDrink != null)
        {
            servedDrink.ReleaseSlot();
            Destroy(servedDrink.gameObject);
            servedDrink = null;
        }

        // Libération du SpawnPoint de table.
        if (tableManager != null && reservedTableIndex >= 0)
        {
            tableManager.ReleaseTable(reservedTableIndex);
            reservedTableIndex = -1;
        }

        // Suppression du client.
        if (customer != null)
        {
            customer.CompleteOrder();
        }
    }

    private void OnDestroy()
    {
        // Sécurité si le client est détruit prématurément.
        if (servedDrink != null)
        {
            servedDrink.ReleaseSlot();
            Destroy(servedDrink.gameObject);
        }

        if (tableManager != null && reservedTableIndex >= 0)
        {
            tableManager.ReleaseTable(reservedTableIndex);
        }
    }
}
