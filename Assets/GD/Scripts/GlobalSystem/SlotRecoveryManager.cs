using System;
using System.Collections.Generic;
using UnityEngine;

public class SlotRecoveryManager : MonoBehaviour
{
    [Serializable]
    public class RecoveryMapping
    {
        public string itemID;
        public Slot targetSlot;
    }

    [Header("Correspondance objets / slots")]
    [SerializeField] private List<RecoveryMapping> recoveryMappings = new List<RecoveryMapping>();

    public bool TryRecoverObject(InteractableObject obj)
    {
        if (obj == null)
            return false;

        if (obj.IsGrabbed || obj.IsSnapped)
            return false;

        if (string.IsNullOrEmpty(obj.itemID))
        {
            Debug.LogWarning("Cet objet n'a pas d'itemID !");
            return false;
        }

        // Cherche le Slot correspondant à l'itemID
        foreach (RecoveryMapping mapping in recoveryMappings)
        {
            if (mapping.itemID == obj.itemID)
            {
                if (mapping.targetSlot == null)
                {
                    Debug.LogWarning("Le Slot de récupération est vide pour : " + mapping.itemID);
                    return false;
                }

                return mapping.targetSlot.TryPlaceObject(obj);
            }
        }

        Debug.LogWarning("Aucun Slot de récupération associé à : " + obj.itemID);
        return false;
    }
}