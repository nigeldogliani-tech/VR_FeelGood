
using System.Collections.Generic;
using UnityEngine;

public class SlotRecoveryManager : MonoBehaviour
{
    [Header("Slots de récupération")]
    [SerializeField] private List<Slot> recoverySlots = new List<Slot>();

    public bool TryRecoverObject(InteractableObject obj)
    {
        if (obj == null)
        {
            Debug.LogWarning("[RecoveryManager] Objet null !");
            return false;
        }

        if (obj.IsGrabbed)
        {
            Debug.Log("[RecoveryManager] Objet tenu !");
            return false;
        }

        if (obj.IsSnapped)
        {
            Debug.Log("[RecoveryManager] Objet déjà placé !");
            return false;
        }

        Debug.Log("[RecoveryManager] Récupération de " + obj.name);

        foreach (Slot slot in recoverySlots)
        {
            if (slot == null)
            {
                Debug.LogWarning("[RecoveryManager] Slot non assigné !");
                continue;
            }

            Debug.Log("[RecoveryManager] Test du slot : " + slot.name);

            if (slot.TryRecoverObject(obj))
            {
                Debug.Log("[RecoveryManager] Récupération réussie dans " + slot.name);
                return true;
            }
        }

        Debug.LogWarning("[RecoveryManager] Aucun slot libre !");
        return false;
    }
}
