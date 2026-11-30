using UnityEngine;

public class ObjectRecoveryZone : MonoBehaviour
{
    [Header("Recovery Settings")]
    [SerializeField] private SlotRecoveryManager recoveryManager;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("[RecoveryZone] Collider détecté : " + other.name);

        InteractableObject obj = other.GetComponentInParent<InteractableObject>();

        if (obj == null)
        {
            Debug.Log("[RecoveryZone] Aucun InteractableObject trouvé sur : " + other.name);
            return;
        }

        Debug.Log("[RecoveryZone] Objet trouvé : " + obj.name + " / ID : " + obj.itemID);

        if (obj.IsGrabbed)
        {
            Debug.Log("[RecoveryZone] Objet tenu, récupération annulée.");
            return;
        }

        if (recoveryManager == null)
        {
            Debug.LogWarning("[RecoveryZone] Aucun SlotRecoveryManager assigné !");
            return;
        }

        Debug.Log("[RecoveryZone] Appel du manager...");

        bool recovered = recoveryManager.TryRecoverObject(obj);

        Debug.Log("[RecoveryZone] Résultat de la récupération : " + recovered);
    }
}