using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// Valide la pression sur le marc à partir de la semelle et du centre réel du panier.
public class TamperScript : MonoBehaviour
{
    [SerializeField] private GameObject tamper;
    [SerializeField] private MakeCoffee MakeCoffee;
    [SerializeField] private Transform semelle;
    [SerializeField] private Transform panier;

    private XRGrabInteractable priseTamper;
    private XRGrabInteractable priseManche;
    private float tempsEnAppui;

    private void Awake()
    {
        priseTamper = tamper ? tamper.GetComponent<XRGrabInteractable>() : null;
        priseManche = GetComponentInParent<XRGrabInteractable>();
    }

    private void LateUpdate()
    {
        if (!MakeCoffee || MakeCoffee.isEmpty || MakeCoffee.isTamped || !semelle || !panier
            || !DeuxMainsOpposees() || !SemelleEnAppui())
        {
            tempsEnAppui = 0f;
            return;
        }

        // Un contact bref ou une traversée accidentelle ne tasse pas le marc.
        tempsEnAppui += Time.deltaTime;
        if (tempsEnAppui >= .08f)
            MakeCoffee.Stamped();
    }

    private bool DeuxMainsOpposees()
    {
        if (!priseTamper || !priseManche || !priseTamper.isSelected || !priseManche.isSelected)
            return false;

        // Un socket et deux interacteurs de la même main ne comptent pas comme deux prises.
        var mainTamper = priseTamper.interactorsSelecting[0].handedness;
        var mainManche = priseManche.interactorsSelecting[0].handedness;
        return mainTamper != InteractorHandedness.None && mainManche != InteractorHandedness.None
            && mainTamper != mainManche;
    }

    private bool SemelleEnAppui()
    {
        Vector3 decalage = semelle.position - panier.position;
        float hauteur = Vector3.Dot(decalage, panier.up);
        Vector3 radial = decalage - panier.up * hauteur;

        // Le bord de la semelle doit rester à l'intérieur du panier, à plat sur le marc.
        return hauteur >= -.007f && hauteur <= .004f && radial.sqrMagnitude <= .007f * .007f
            && Vector3.Dot(semelle.up, panier.up) >= .966f;
    }
}
