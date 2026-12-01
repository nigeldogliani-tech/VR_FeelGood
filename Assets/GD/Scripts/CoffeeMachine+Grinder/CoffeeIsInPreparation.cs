using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit;

public class CoffeeIsInPreparation : MonoBehaviour
{
    [SerializeField] private GameObject rbFilter;
    public GameObject rbCup;
    [SerializeField] private GameObject rbLever;

    // Nom EXACT de l'Interaction Layer (Project Settings > XR Plug-in Management > XR Interaction Toolkit)
    [SerializeField] private string lockLayerName = "locker";
    [SerializeField] private float lockDuration = 5f;

    private XRGrabInteractable filterGrab;
    private InteractableObject leverInteractable;
    private InteractableObject cupInteractable;

    private InteractionLayerMask originalMask; // masque d'origine du filtre
    private Coroutine lockRoutine;             // non nul = verrouillage déjà en cours

    void Awake()
    {
        // On récupère chaque composant UNE fois, et on signale tout de suite ce qui manque.
        if (rbFilter != null)
            filterGrab = rbFilter.GetComponentInChildren<XRGrabInteractable>();

        if (rbLever != null)
            leverInteractable = rbLever.GetComponentInChildren<InteractableObject>();

        // GetComponentInParent cherche sur l'objet lui-même PUIS sur ses parents :
        // ça couvre le cas où rbCup désigne un enfant (comme "Collider").
        if (rbCup != null)
            cupInteractable = rbCup.GetComponentInParent<InteractableObject>();

        if (filterGrab == null)
            Debug.LogError("CoffeeIsInPreparation : XRGrabInteractable introuvable sur rbFilter.", this);
        if (leverInteractable == null)
            Debug.LogError("CoffeeIsInPreparation : InteractableObject introuvable sur rbLever.", this);
        if (cupInteractable == null)
            Debug.LogError("CoffeeIsInPreparation : InteractableObject introuvable sur rbCup (ni sur ses parents).", this);
    }

    public void DesableRigidbodyOfCupLeverAndFilter()
    {
        // Déjà verrouillé : on ne relance pas une deuxième coroutine
        if (lockRoutine != null)
            return;

        if (leverInteractable != null)
            leverInteractable.enabled = false;

        if (cupInteractable != null)
            cupInteractable.enabled = false;

        if (filterGrab != null)
        {
            originalMask = filterGrab.interactionLayers; // sauvegarde AVANT de modifier
            filterGrab.interactionLayers = InteractionLayerMask.GetMask(lockLayerName);
        }

        lockRoutine = StartCoroutine(DelayToMakeCoffee());
    }

    IEnumerator DelayToMakeCoffee()
    {
        yield return new WaitForSeconds(lockDuration);
        Unlock();
    }

    private void Unlock()
    {
        if (leverInteractable != null)
            leverInteractable.enabled = true;

        if (cupInteractable != null)
            cupInteractable.enabled = true;

        if (filterGrab != null)
            filterGrab.interactionLayers = originalMask; // on remet le masque d'origine

        lockRoutine = null;
    }

    // Si ce GameObject est désactivé pendant le délai, la coroutine s'arrête :
    // on déverrouille pour ne pas laisser les objets bloqués.
    void OnDisable()
    {
        if (lockRoutine != null)
        {
            StopCoroutine(lockRoutine);
            Unlock();
        }
    }
}