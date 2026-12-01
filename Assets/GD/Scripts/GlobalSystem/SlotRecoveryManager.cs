using System.Collections.Generic;
using UnityEngine;

public class SlotRecoveryManager : MonoBehaviour
{
    [Header("Slots de récupération")]
    [SerializeField] private List<Slot> recoverySlots = new List<Slot>();

    // Objets en attente de récupération
    private List<InteractableObject> pendingObjects = new List<InteractableObject>();

    public bool TryRecoverObject(InteractableObject obj)
    {
        if (obj == null || obj.IsGrabbed || obj.IsSnapped)
            return false;

        Debug.Log("[RecoveryManager] Récupération de " + obj.name);

        // Essaye immédiatement les slots
        if (TryPlaceInFreeSlot(obj))
            return true;

        // Aucun slot libre : on mémorise l'objet
        if (!pendingObjects.Contains(obj))
        {
            pendingObjects.Add(obj);
            Debug.Log("[RecoveryManager] Objet ajouté à la liste d'attente : " + obj.name);
        }

        return false;
    }

    private bool TryPlaceInFreeSlot(InteractableObject obj)
    {
        foreach (Slot slot in recoverySlots)
        {
            if (slot == null)
                continue;

            if (slot.TryRecoverObject(obj))
                return true;
        }

        return false;
    }

    // Appelé lorsqu'un slot recovery se libère
    public void TryRecoverPendingObjects()
    {
        for (int i = 0; i < pendingObjects.Count; i++)
        {
            InteractableObject obj = pendingObjects[i];

            // Objet détruit ou devenu invalide
            if (obj == null)
            {
                pendingObjects.RemoveAt(i);
                i--;
                continue;
            }

            // Objet repris en main : on le retire de l'attente
            if (obj.IsGrabbed || obj.IsSnapped)
            {
                pendingObjects.RemoveAt(i);
                i--;
                continue;
            }

            // Essaye de récupérer l'objet
            if (TryPlaceInFreeSlot(obj))
            {
                Debug.Log("[RecoveryManager] Objet en attente récupéré : " + obj.name);
                pendingObjects.RemoveAt(i);
                i--;
            }
        }
    }
}
