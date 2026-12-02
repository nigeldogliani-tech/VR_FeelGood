using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class CoffeeIsInPreparation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject rbFilter;
    [SerializeField] private GameObject rbLever;

    [Header("Settings")]
    [SerializeField] private string lockLayerName = "locker";

    private XRGrabInteractable filterGrab;
    private InteractableObject leverInteractable;

    private XRGrabInteractable[] cupGrabs;
    private InteractionLayerMask[] originalCupMasks;

    private InteractionLayerMask originalFilterMask;
    private InteractionLayerMask originalLeverMask;

    private InteractionLayerMask lockMask;

    private bool isPreparing;

    private void Awake()
    {
        if (rbFilter != null)
            filterGrab = rbFilter.GetComponentInChildren<XRGrabInteractable>();

        if (rbLever != null)
            leverInteractable =
                rbLever.GetComponentInChildren<InteractableObject>();

        lockMask = InteractionLayerMask.GetMask(lockLayerName);

        if (filterGrab == null)
            Debug.LogError("[CoffeePreparation] Filtre introuvable !", this);

        if (leverInteractable == null)
            Debug.LogError("[CoffeePreparation] Levier introuvable !", this);

        if (lockMask == 0)
            Debug.LogError(
                "[CoffeePreparation] Interaction Layer locker introuvable !",
                this
            );
    }

    // Reçoit la tasse depuis le Slot.
    public void SetCup(InteractableObject cup)
    {
        if (isPreparing)
            return;

        if (cup == null)
        {
            cupGrabs = null;
            originalCupMasks = null;
            return;
        }

        // Récupère tous les XRGrabInteractable de la tasse
        // et de ses enfants.
        cupGrabs = cup.GetComponentsInChildren<XRGrabInteractable>(true);

        originalCupMasks = new InteractionLayerMask[cupGrabs.Length];

        for (int i = 0; i < cupGrabs.Length; i++)
        {
            originalCupMasks[i] = cupGrabs[i].interactionLayers;
        }

        Debug.Log("[CoffeePreparation] Tasse enregistrée : " + cup.name);
    }

    // Appelée au début de la préparation.
    public bool BeginPreparation()
    {
        if (isPreparing)
            return false;

        if (cupGrabs == null || cupGrabs.Length == 0)
        {
            Debug.LogWarning("[CoffeePreparation] Aucune tasse enregistrée !");
            return false;
        }

        isPreparing = true;

        // Verrouille tous les composants de saisie de la tasse.
        for (int i = 0; i < cupGrabs.Length; i++)
        {
            if (cupGrabs[i] != null)
                cupGrabs[i].interactionLayers = lockMask;
        }

        // Verrouille le filtre.
        if (filterGrab != null)
        {
            originalFilterMask = filterGrab.interactionLayers;
            filterGrab.interactionLayers = lockMask;
        }

        // Verrouille le levier sans désactiver son composant.
        if (leverInteractable != null)
        {
            originalLeverMask = leverInteractable.interactionLayers;
            leverInteractable.interactionLayers = lockMask;
        }

        Debug.Log("[CoffeePreparation] Tasse, filtre et levier verrouillés.");

        return true;
    }

    // Appelée lorsque le café est complètement préparé.
    public void EndPreparation()
    {
        if (!isPreparing)
            return;

        // Restaure les Interaction Layers de la tasse.
        if (cupGrabs != null && originalCupMasks != null)
        {
            for (int i = 0; i < cupGrabs.Length; i++)
            {
                if (cupGrabs[i] != null)
                    cupGrabs[i].interactionLayers = originalCupMasks[i];
            }
        }

        // Restaure le filtre.
        if (filterGrab != null)
            filterGrab.interactionLayers = originalFilterMask;

        // Restaure le levier.
        if (leverInteractable != null)
            leverInteractable.interactionLayers = originalLeverMask;

        isPreparing = false;

        Debug.Log("[CoffeePreparation] Tasse déverrouillée !");
    }

    private void OnDisable()
    {
        EndPreparation();
    }
}
