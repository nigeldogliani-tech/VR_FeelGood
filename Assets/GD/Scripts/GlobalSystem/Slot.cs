using UnityEngine;
using System.Collections.Generic;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
public enum SlotType
{
    FreePlacement,
    FixedPlacement
}

public class Slot : MonoBehaviour
{
    [SerializeField] private MakeCoffee makeCoffee;
    [Header("Slot Settings")]
    public SlotType slotType;

    public string acceptedItemID;
    public Transform snapPoint;

    private InteractableObject currentObject;
    public bool HasObject => currentObject != null;

    [Header("Delivery Settings")]
    [SerializeField] private bool isDeliverySlot;

    [SerializeField] private CustomerManager customerManager;
    [SerializeField] private CoffeeIsInPreparation coffeeIsInPreparation;

    [Header("Recovery Settings")]
    [SerializeField] private bool disableAutomaticPlacement = false;


    private void OnTriggerStay(Collider other)
    {
        if (disableAutomaticPlacement)
            return;

        Debug.Log("OnTriggerStay : " + other.name);

        InteractableObject obj = other.GetComponentInParent<InteractableObject>();

        if (obj == null)
        {
            Debug.Log("Pas d'InteractableObject trouvé !");
            return;
        }

        if (boissonsEnAttente.Count == 0)
            TryPlaceObject(obj);
    }


    // Méthode utilisable par le Slot et par d'autres scripts.
    public bool TryPlaceObject(InteractableObject obj) => TryPlaceObject(obj, false);

    private bool TryPlaceObject(InteractableObject obj, bool boissonRecuperee)
    {
        if (obj == null)
        {
            return false;
        }

        // Vérifie que le Slot est libre.
        if (currentObject != null)
        {
            return false;
        }

        // Vérifie que l'objet n'est pas déjà placé.
        if (obj.IsSnapped)
        {
            return false;
        }

        // Vérifie que le joueur ne tient pas l'objet.
        if (obj.IsGrabbed)
        {
            return false;
        }

        // Vérifie l'ID si renseigné(rien = libre)
        if (!boissonRecuperee && !string.IsNullOrEmpty(acceptedItemID) && obj.itemID != acceptedItemID)
        {
            return false;
        }

        // sp bar acceptent que final drink
        if (isDeliverySlot && !obj.isFinalDrink)
        {
            return false;
        }

        if (snapPoint == null)
        {
            Debug.LogWarning("Le SnapPoint du Slot n'est pas renseigné !");
            return false;
        }

        // Place l'objet selon le type de Slot.
        obj.SnapToSlot(snapPoint, this, slotType);

        if (coffeeIsInPreparation != null)
        {
            coffeeIsInPreparation.SetCup(obj);
        }

        currentObject = obj;

        if (makeCoffee != null)
        {
            CupState cupState = obj.GetComponentInChildren<CupState>();

            if (cupState != null)
                makeCoffee.cupIsEmpty = cupState.cupIsEmpty;

            makeCoffee.cupIsPlaced = true;
            makeCoffee.SetCurrentCup(obj);
        }
        return true;
    }
    private readonly Queue<InteractableObject> boissonsEnAttente = new();

    // Le slot réserve la priorité aux boissons tombées sans éjecter la tasse déjà en place.
    public void RecupererBoisson(InteractableObject boisson)
    {
        if (currentObject == boisson || boissonsEnAttente.Contains(boisson))
            return;

        if (boisson.IsGrabbed)
            boisson.interactionManager.CancelInteractableSelection((IXRSelectInteractable)boisson);
        boisson.ReleaseSlot();
        if (TryPlaceObject(boisson, true))
            return;

        boissonsEnAttente.Enqueue(boisson);
        boisson.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        if (HasObject || boissonsEnAttente.Count == 0)
            return;

        var boisson = boissonsEnAttente.Dequeue();
        if (!boisson)
            return;
        boisson.gameObject.SetActive(true);
        TryPlaceObject(boisson, true);
    }

    public bool TryRecoverObject(InteractableObject obj)
    {
        Debug.Log("[Slot Recovery] Tentative dans : " + name);

        if (obj == null)
            return false;

        if (currentObject != null)
        {
            Debug.Log("[Slot Recovery] Slot occupé !");
            return false;
        }

        if (obj.IsGrabbed)
        {
            Debug.Log("[Slot Recovery] Objet encore tenu !");
            return false;
        }

        if (snapPoint == null)
        {
            Debug.LogWarning("[Slot Recovery] SnapPoint manquant !");
            return false;
        }

        if (obj.IsSnapped)
        {
            Debug.Log("[Slot Recovery] Objet déjà snapped !");
            return false;
        }

        obj.SnapToSlot(snapPoint, this, slotType);

        // Vérifie que le snapping a réellement eu lieu
        if (!obj.IsSnapped)
        {
            Debug.LogWarning("[Slot Recovery] Snap échoué !");
            return false;
        }

        currentObject = obj;

        Debug.Log("[Slot Recovery] Objet récupéré dans " + name);

        return true;
    }

    public bool ValidateCurrentOrder()
    {
        //c'est delivery slot? 
        if (!isDeliverySlot)
        {
            Debug.LogWarning("po delivery slot!");
            return false;
        }

        // y'a une boisson ouuu? 
        if (currentObject == null)
        {
            Debug.Log("po de boisson !");
            return false;
        }

        //est ce que ya un customer manager? 
        if (customerManager == null)
        {
            Debug.LogWarning("po de cm !");
            return false;
        }

        InteractableObject deliveredObject = currentObject;//ref boisson 
        // Les tasses de l'armoire sont réutilisables après la livraison.
        var rangement = deliveredObject.GetComponent<RetourOrigine>();
        bool orderValidated = customerManager.TryValidateOrder(deliveredObject.itemID,
            rangement ? null : deliveredObject.gameObject);

        if (!orderValidated)
        {
            Debug.Log("personne veut de toi");
            return false;
        }

        Debug.Log("drink consommée : " + deliveredObject.itemID);

        if (rangement) rangement.Replacer();
        else ClearSlot(deliveredObject);
        {
            return true;
        }
    }
    public void FillCup()
    {
        if (currentObject == null || makeCoffee == null)
        {
            return;
        }
        CupState cupState = currentObject.GetComponentInChildren<CupState>();

        if (cupState != null)
        {
            cupState.cupIsEmpty = makeCoffee.cupIsEmpty;
        }
    }
    public void ClearSlot(InteractableObject obj)
    {
        if (currentObject == obj)
        {
            if (makeCoffee != null)
            {
                makeCoffee.cupIsPlaced = false;
                makeCoffee.SetCurrentCup(null);
            }

            currentObject = null;

            // Si ce slot est un slot recovery,
            // on retente de récupérer les objets au sol.
            if (disableAutomaticPlacement)
            {
                SlotRecoveryManager manager = FindFirstObjectByType<SlotRecoveryManager>();

                if (manager != null)
                {
                    manager.TryRecoverPendingObjects();
                }
            }
        }
    }

}