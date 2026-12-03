using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// Le tassage valide le contact entre les volumes de collision existants.
[RequireComponent(typeof(BoxCollider))]
public class TamperScript : MonoBehaviour
{
    [SerializeField] private GameObject tamper;
    [SerializeField] private MakeCoffee MakeCoffee;

    private XRGrabInteractable priseTamper;
    private XRGrabInteractable priseManche;
    private BoxCollider zoneManche;
    private BoxCollider[] zonesTamper;

    private void Awake()
    {
        if (tamper)
        {
            priseTamper = tamper.GetComponent<XRGrabInteractable>();
            zonesTamper = tamper.GetComponentsInChildren<BoxCollider>();
        }
        priseManche = GetComponentInParent<XRGrabInteractable>();
        zoneManche = GetComponent<BoxCollider>();
    }

    private void LateUpdate()
    {
        if (!MakeCoffee || MakeCoffee.isEmpty || MakeCoffee.isTamped || !zoneManche.enabled || !DeuxMainsOpposees())
            return;

        // Teste les boîtes dans leur orientation réelle, même pendant une saisie cinématique.
        Transform manche = zoneManche.transform;
        foreach (var zone in zonesTamper)
        {
            if (!zone.enabled || !zone.gameObject.activeInHierarchy)
                continue;

            Transform outil = zone.transform;
            if (Physics.ComputePenetration(zoneManche, manche.position, manche.rotation,
                    zone, outil.position, outil.rotation, out _, out _))
            {
                MakeCoffee.Stamped();
                return;
            }
        }
    }

    private bool DeuxMainsOpposees()
    {
        if (!priseTamper || !priseManche || !priseTamper.isSelected || !priseManche.isSelected)
            return false;

        // Un socket ou deux interacteurs de la même main ne comptent pas comme deux prises.
        var mainTamper = priseTamper.interactorsSelecting[0].handedness;
        var mainManche = priseManche.interactorsSelecting[0].handedness;
        return mainTamper != InteractorHandedness.None && mainManche != InteractorHandedness.None
            && mainTamper != mainManche;
    }
}
