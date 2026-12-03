using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Filtering;

public class FilterSocketDetection : MonoBehaviour, IXRSelectFilter
{
    [SerializeField] private XRSocketInteractor socket;
    [SerializeField] private MakeCoffee makeCoffee;

    [SerializeField] private XRGrabInteractable manche;
    public bool canProcess => isActiveAndEnabled;

    // Un panier déjà clipsé reste en place pendant l'extraction, même une fois la mouture consommée.
    public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable)
    {
        if (!manche)
            return true;
        return ReferenceEquals(interactable, manche)
            && (socket.IsSelecting(interactable) || (makeCoffee && !makeCoffee.isEmpty && makeCoffee.isTamped));
    }

    private void Awake()
    {
        if (socket == null)
            socket = GetComponent<XRSocketInteractor>();

        socket.selectFilters.Add(this);
        socket.selectEntered.AddListener(OnFilterPlaced);
        socket.selectExited.AddListener(OnFilterRemoved);
    }

    private void OnFilterPlaced(SelectEnterEventArgs args)
    {
        // Le manche du projet utilise directement XRGrabInteractable.
        if (manche && !ReferenceEquals(args.interactableObject, manche))
            return;

        makeCoffee.placedEnable();
        Debug.Log("[Filter] Filtre placé dans la machine !");
    }

    private void OnFilterRemoved(SelectExitEventArgs args)
    {
        makeCoffee.placedDisable();
        Debug.Log("[Filter] Filtre retiré de la machine !");
    }

    private void OnDestroy()
    {
        if (socket != null)
        {
            socket.selectFilters.Remove(this);
            socket.selectEntered.RemoveListener(OnFilterPlaced);
            socket.selectExited.RemoveListener(OnFilterRemoved);
        }
    }
}
