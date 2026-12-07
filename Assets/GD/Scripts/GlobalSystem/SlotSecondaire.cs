using UnityEngine;
using System.Collections.Generic;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public enum SlotSecondaireType
{
    FreePlacement,
    FixedPlacement
}

public class SlotSecondaire : MonoBehaviour
{
    [SerializeField] private MakeCoffee makeCoffee;

    [Header("Slot Settings")]
    public SlotSecondaireType slotType;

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

    private readonly Queue<InteractableObject> boissonsEnAttente = new();

    private void OnTriggerStay(Collider other)
    {
        if (disableAutomaticPlacement)
            return;

        InteractableObject obj = other.GetComponentInParent<InteractableObject>();

        if (obj == null)
            return;

        if (boissonsEnAttente.Count == 0)
            TryPlaceObject(obj);
    }

    public bool TryPlaceObject(InteractableObject obj) =>
        TryPlaceObject(obj, false);

    private bool TryPlaceObject(InteractableObject obj, bool boissonRecuperee)
    {
        if (obj == null)
            return false;

        if (currentObject != null)
            return false;

        if (obj.IsSnapped)
            return false;

        if (obj.IsGrabbed)
            return false;

        if (!boissonRecuperee &&
            !string.IsNullOrEmpty(acceptedItemID) &&
            obj.itemID != acceptedItemID)
            return false;

        if (isDeliverySlot && !obj.isFinalDrink)
            return false;

        if (snapPoint == null)
            return false;

        obj.SnapToSlot(snapPoint, this, slotType);

        if (coffeeIsInPreparation != null)
            coffeeIsInPreparation.SetCup(obj);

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

    public void RecupererBoisson(InteractableObject boisson)
    {
        if (currentObject == boisson || boissonsEnAttente.Contains(boisson))
            return;

        if (boisson.IsGrabbed)
            boisson.interactionManager.CancelInteractableSelection(
                (IXRSelectInteractable)boisson
            );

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
            return false;

        if (obj.IsGrabbed)
            return false;

        if (snapPoint == null)
            return false;

        if (obj.IsSnapped)
            return false;

        obj.SnapToSlot(snapPoint, this, slotType);

        if (tutorialManager != null)
            tutorialManager.CompleteStep(7);

        if (!obj.IsSnapped)
            return false;

        currentObject = obj;
        return true;
    }

    public bool ValidateCurrentOrder()
    {
        if (!isDeliverySlot)
            return false;

        if (!currentObject || !currentObject.isFinalDrink || livraisonAcceptee)
            return false;

        if (customerManager == null)
            return false;

        InteractableObject deliveredObject = currentObject;

        bool orderValidated = customerManager.TryValidateOrder(
            deliveredObject.itemID,
            deliveredObject.gameObject
        );

        if (!orderValidated)
            return false;

        livraisonAcceptee = true;

        return true;
    }

    public void FillCup()
    {
        if (currentObject == null || makeCoffee == null)
            return;

        CupState cupState = currentObject.GetComponentInChildren<CupState>();

        if (cupState != null)
            cupState.cupIsEmpty = makeCoffee.cupIsEmpty;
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

            if (disableAutomaticPlacement)
            {
                SlotRecoveryManager manager =
                    FindFirstObjectByType<SlotRecoveryManager>();

                if (manager != null)
                    manager.TryRecoverPendingObjects();
            }
        }
    }
}
