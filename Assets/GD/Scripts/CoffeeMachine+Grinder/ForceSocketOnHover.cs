using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ForceSocketOnHover : MonoBehaviour
{
    [SerializeField] private XRSocketInteractor socket;

    void Awake()
    {
        if (socket == null)
            socket = GetComponent<XRSocketInteractor>();

        // TODO 1 : on s'abonne à l'événement de survol du socle
        socket.hoverEntered.AddListener(OnSocketHover);
    }

    private void OnSocketHover(HoverEnterEventArgs args)
    {
        // TODO 2 : on convertit l'objet vers le type "sélectionnable"
        IXRSelectInteractable interactable = args.interactableObject as IXRSelectInteractable;

        // TODO 3 : rien à faire si le cast a échoué ou si l'objet n'est pas tenu
        if (interactable == null || !interactable.isSelected)
            return;

        XRInteractionManager manager = socket.interactionManager;

        // TODO 4 : on parcourt à l'envers car SelectExit retire l'interactor de la liste
        for (int i = interactable.interactorsSelecting.Count - 1; i >= 0; i--)
        {
            IXRSelectInteractor holder = interactable.interactorsSelecting[i];

            // le socle lui-même ne doit pas être forcé à lâcher
            if (holder == (IXRSelectInteractor)socket)
                continue;

            // TODO 5 : on force cette main à lâcher l'objet
            manager.SelectExit(holder, interactable);
        }
    }

    void OnDestroy()
    {
        // TODO 6 : on se désabonne
        if (socket != null)
            socket.hoverEntered.RemoveListener(OnSocketHover);
    }
}