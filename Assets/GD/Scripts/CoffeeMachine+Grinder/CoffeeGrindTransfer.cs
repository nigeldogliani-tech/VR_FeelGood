using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class CoffeeGroundTransfer : MonoBehaviour
{
    [Header("Objets")]
    [SerializeField] private InteractableObject socle;
    [SerializeField] private XRGrabInteractable filter;

    [Header("Gestion du café")]
    [SerializeField] private MakeCoffee makeCoffee;

    private void OnTriggerStay(Collider other)
    {
        if (socle == null || filter == null || makeCoffee == null)
            return;

        // Vérifie que le filtre est bien l'objet qui touche la zone.
        XRGrabInteractable touchedFilter =
            other.GetComponentInParent<XRGrabInteractable>();

        if (touchedFilter != filter)
            return;

        // Les deux objets doivent être tenus.
        if (!socle.IsGrabbed || !filter.isSelected)
            return;

        // Vérifie les états avant de tenter le transfert.
        if (makeCoffee.drawerIsEmpty)
        {
            Debug.Log("[Transfer] Le socle est vide.");
            return;
        }

        if (!makeCoffee.isEmpty)
        {
            Debug.Log("[Transfer] Le filtre contient déjà du marc.");
            return;
        }

        if (makeCoffee.drawerIsInPlace)
        {
            Debug.Log("[Transfer] Le socle est encore dans la machine.");
            return;
        }

        // Transfert du marc.
        bool success = makeCoffee.TryTransferCoffeeToFilter(
            socle,
            filter
        );

        if (success)
        {
            Debug.Log("[Transfer] MARC TRANSFÉRÉ AVEC SUCCÈS !");
        }
    }
}
