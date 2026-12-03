using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class CoffeeGroundTransfer : MonoBehaviour
{
    [Header("Objets")]
    [SerializeField] private InteractableObject socle;
    [SerializeField] private XRGrabInteractable filter;

    [Header("Gestion du café")]
    [SerializeField] private MakeCoffee makeCoffee;

    [Header("Son du transfert")]
    [SerializeField] private AudioSource transferSound;

    private bool soundPlayed = false;

    private void OnTriggerStay(Collider other)
    {
        if (socle == null || filter == null || makeCoffee == null)
            return;

        XRGrabInteractable touchedFilter =
            other.GetComponentInParent<XRGrabInteractable>();

        if (touchedFilter != filter)
            return;

        // Les deux objets doivent être tenus.
        if (!socle.IsGrabbed || !filter.isSelected)
            return;

        // Le socle doit contenir du marc.
        if (makeCoffee.drawerIsEmpty)
            return;

        // Le filtre doit être vide.
        if (!makeCoffee.isEmpty)
            return;

        // Le socle ne doit pas être dans la machine.
        if (makeCoffee.drawerIsInPlace)
            return;

        // Transfert du marc.
        bool success = makeCoffee.TryTransferCoffeeToFilter(
            socle,
            filter
        );

        if (success)
        {
            // Jouer le son une seule fois.
            if (!soundPlayed && transferSound != null)
            {
                transferSound.Play();
                soundPlayed = true;
            }

            Debug.Log("[Transfer] MARC TRANSFÉRÉ AVEC SUCCÈS !");
        }
    }
}
