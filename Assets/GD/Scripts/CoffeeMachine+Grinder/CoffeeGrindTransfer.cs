using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class CoffeeGroundTransfer : MonoBehaviour
{
    [Header("Objets")]
    [SerializeField] private InteractableObject socle;
    [SerializeField] private XRGrabInteractable filter;

    [Header("Gestion du café")]
    [SerializeField] private MakeCoffee makeCoffee;

    private bool transferDone = false;

    private void OnTriggerStay(Collider other)
    {
        Debug.Log("[Transfer] Un objet touche la zone.");

        if (transferDone)
            return;

        if (socle == null || filter == null || makeCoffee == null)
        {
            Debug.LogWarning("[Transfer] Une référence manque dans l'Inspector !");
            return;
        }

        // Recherche le XRGrabInteractable sur l'objet touché
        XRGrabInteractable touchedFilter =
            other.GetComponentInParent<XRGrabInteractable>();

        if (touchedFilter != filter)
            return;

        Debug.Log("[Transfer] Le filtre touche le socle.");

        // Vérifie que les deux objets sont attrapés
        if (!socle.IsGrabbed || !filter.isSelected)
        {
            Debug.Log("[Transfer] Les deux objets doivent être tenus !");
            return;
        }

        Debug.Log("[Transfer] Les deux objets sont tenus.");

        // Tente le transfert du marc
        bool success = makeCoffee.TryTransferCoffeeToFilter(
            socle,
            filter
        );

        if (success)
        {
            transferDone = true;
            Debug.Log("[Transfer] MARC TRANSFÉRÉ AVEC SUCCÈS !");
        }
    }

    public void ResetTransfer()
    {
        transferDone = false;
    }
}
