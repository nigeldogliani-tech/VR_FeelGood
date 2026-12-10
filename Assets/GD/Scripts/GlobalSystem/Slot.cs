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
    private bool livraisonAcceptee;
    public bool HasObject => currentObject != null;

    [Header("Delivery Settings")]
    [SerializeField] private bool isDeliverySlot;

    [SerializeField] private CustomerManager customerManager;
    [SerializeField] private CoffeeIsInPreparation coffeeIsInPreparation;

    [Header("Recovery Settings")]
    [SerializeField] private bool disableAutomaticPlacement = false;
    [SerializeField] private TutorialManager tutorialManager;



    private void OnTriggerStay(Collider other)
    {
        if (disableAutomaticPlacement)
            return;

        InteractableObject obj = other.GetComponentInParent<InteractableObject>();

        if (obj == null)
        {
            return;
        }

        if (boissonsEnAttente.Count == 0)
            TryPlaceObject(obj);
    }
    public bool TryPlaceObject(InteractableObject obj) => TryPlaceObject(obj, false);// Méthode utilisable par le Slot et par d'autres scripts.

    private bool TryPlaceObject(InteractableObject obj, bool boissonRecuperee)
    {
        if (obj == null)
        {
            return false;
        }

        if (currentObject != null)// Vérifie que le Slot est libre.
        {
            return false;
        }

        if (obj.IsSnapped)// Vérifie que l'objet n'est pas déjà placé.
        {
            return false;
        }

        if (obj.IsGrabbed)// Vérifie que le joueur ne tient pas l'objet.
        {
            return false;
        }

        if (!boissonRecuperee && !string.IsNullOrEmpty(acceptedItemID) && obj.itemID != acceptedItemID)// Vérifie l'ID si renseigné(rien = libre)
        {
            return false;
        }

        if (isDeliverySlot && !obj.isFinalDrink)// sp bar acceptent que final drink
        {
            return false;
        }

        if (snapPoint == null)
        {
            return false;
        }

        obj.SnapToSlot(snapPoint, this, slotType);// Place l'objet selon le type de Slot.
        if (isDeliverySlot && tutorialManager != null)
        {
            tutorialManager.CompleteStep(7);
        }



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
    private readonly Queue<InteractableObject> boissonsEnAttente = new();// Le slot réserve la priorité aux boissons tombées sans éjecter la tasse déjà en place.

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

        if (obj == null)
            return false;

        if (currentObject != null)
        {
            return false;
        }

        if (obj.IsGrabbed)
        {
            return false;
        }

        if (snapPoint == null)
        {
            return false;
        }

        if (obj.IsSnapped)
        {
            return false;
        }

        obj.SnapToSlot(snapPoint, this, slotType);

        {
            Debug.Log("blilililili");
           
        }

        if (!obj.IsSnapped)// Vérifie que le snapping a réellement eu lieu
        {
            return false;
        }

        currentObject = obj;
        return true;
    }

    public bool ValidateCurrentOrder()
    {
        if (!isDeliverySlot)//c'est delivery slot? 
        {
            return false;
        }
       

        if (!currentObject || !currentObject.isFinalDrink || livraisonAcceptee)// La même tasse ne peut pas valider une deuxième commande pendant la consommation.
        {
            return false;
        }

       

        if (customerManager == null)//est ce que ya un customer manager?
        {
            return false;
        }

        InteractableObject deliveredObject = currentObject;//ref boisson 
        bool orderValidated = customerManager.TryValidateOrder(deliveredObject.itemID, deliveredObject.gameObject);

       

        if (!orderValidated)
        {
            return false;
        }

        livraisonAcceptee = true;
        
        return true;
    }
    public void RemoveDeliveredCup(InteractableObject obj)
    {
        if (obj == null || currentObject != obj || !isDeliverySlot)// Vérifie que c'est bien la tasse actuellement placée sur ce slot.
            return;

        ClearSlot(obj);// Libère les références du slot.

        Destroy(obj.gameObject);// Détruit uniquement la tasse livrée.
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
            livraisonAcceptee = false;

            if (disableAutomaticPlacement)// Si ce slot est un slot recovery,on retente de récupérer les objets au sol.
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
