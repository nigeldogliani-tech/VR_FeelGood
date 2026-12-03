using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Retient la pose initiale de chaque accessoire ou tasse.
public class RetourOrigine : MonoBehaviour
{
    Vector3 position;
    Quaternion rotation;
    void Start() { position = transform.position; rotation = transform.rotation; }

    public void Replacer()
    {
        // Libère la prise avant la téléportation pour éviter que la main rappelle l'objet.
        var prise = GetComponent<XRGrabInteractable>();
        if (prise && prise.isSelected) prise.interactionManager.CancelInteractableSelection((IXRSelectInteractable)prise);
        // Une tasse rangee est videe et stabilisee pour le prochain service.
        var objet = GetComponent<InteractableObject>();
        if (objet) objet.ReleaseSlot();
        var tasse = GetComponent<CupState>();
        if (tasse) tasse.ResetCup();
        var corps = GetComponent<Rigidbody>();
        if (corps && !corps.isKinematic)
        {
            corps.linearVelocity = Vector3.zero;
            corps.angularVelocity = Vector3.zero;
        }
        transform.SetPositionAndRotation(position, rotation);
        if (corps)
        {
            corps.position = position;
            corps.rotation = rotation;
            if (tasse) corps.isKinematic = true;
        }
    }
}
