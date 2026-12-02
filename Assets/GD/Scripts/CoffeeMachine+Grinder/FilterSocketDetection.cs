using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class FilterSocketDetection : MonoBehaviour
{
    [SerializeField] private XRSocketInteractor socket;
    [SerializeField] private MakeCoffee makeCoffee;

    private void Awake()
    {
        if (socket == null)
            socket = GetComponent<XRSocketInteractor>();

        socket.selectEntered.AddListener(OnFilterPlaced);
        socket.selectExited.AddListener(OnFilterRemoved);
    }

    private void OnFilterPlaced(SelectEnterEventArgs args)
    {
        InteractableObject filter =
            args.interactableObject.transform
            .GetComponentInParent<InteractableObject>();

        if (filter == null)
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
            socket.selectEntered.RemoveListener(OnFilterPlaced);
            socket.selectExited.RemoveListener(OnFilterRemoved);
        }
    }
}
