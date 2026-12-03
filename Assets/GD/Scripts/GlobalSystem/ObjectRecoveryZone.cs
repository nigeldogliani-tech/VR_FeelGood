using UnityEngine;

public class ObjectRecoveryZone : MonoBehaviour
{
    [Header("Recovery Settings")]
    [SerializeField] private SlotRecoveryManager recoveryManager;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("[RecoveryZone] Collider détecté : " + other.name);

        // Les objets ranges retrouvent leur propre emplacement.
        var origine = other.GetComponentInParent<RetourOrigine>();
        if (origine) { origine.Replacer(); return; }
        InteractableObject obj = other.GetComponentInParent<InteractableObject>();

        if (obj == null)
        {
            Debug.Log("[RecoveryZone] Aucun InteractableObject !");
            return;
        }

        Debug.Log("[RecoveryZone] Objet : " + obj.name + " / ID : " + obj.itemID);

        if (obj.IsGrabbed)
        {
            Debug.Log("[RecoveryZone] Objet tenu, récupération annulée.");
            return;
        }

        if (recoveryManager == null)
        {
            Debug.LogWarning("[RecoveryZone] Manager non assigné !");
            return;
        }

        recoveryManager.TryRecoverObject(obj);
    }
}
