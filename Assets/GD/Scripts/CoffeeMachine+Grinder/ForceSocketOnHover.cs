using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ForceSocketOnHover : MonoBehaviour
{
    [SerializeField] private XRSocketInteractor socket;

    private FilterSocketDetection filtre;

    void Awake()
    {
        if (socket == null)
        {
            socket = GetComponent<XRSocketInteractor>();
        }
        filtre = GetComponent<FilterSocketDetection>();
        socket.hoverEntered.AddListener(OnSocketHover);
    }

    private void OnSocketHover(HoverEnterEventArgs args)
    {
        IXRSelectInteractable interactable = args.interactableObject as IXRSelectInteractable;

        if (interactable == null || !interactable.isSelected)
        {
            return;
        }

        // La main garde le manche tant que le socket refuse la recette.
        if (filtre && !filtre.Process(socket, interactable))
            return;

        XRInteractionManager manager = socket.interactionManager;

        for (int i = interactable.interactorsSelecting.Count - 1; i >= 0; i--)
        {
            IXRSelectInteractor holder = interactable.interactorsSelecting[i];

            if (holder == (IXRSelectInteractor)socket)
            {
                continue;
            }

            manager.SelectExit(holder, interactable);
        }
    }

    void OnDestroy()
    {
        if (socket != null)
        {
            socket.hoverEntered.RemoveListener(OnSocketHover);
        }
    }
}