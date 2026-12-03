using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
// Convertit la traction de la main en un angle limité par la charnière.
public class LeverVRController : MonoBehaviour
{

    public XRGrabInteractable grab;
    public HingeJoint hinge;
    public Rigidbody rb;

    [Header("Grab Line")]
    public Transform rodStart;
    public Transform rodEnd;

    private IXRSelectInteractor interactor;

    public float? AngleDemande { get; private set; }

    private Vector3 initialGrabDirection;
    private Quaternion initialLeverRotation;
    private Quaternion rotationRepos;
    private float initialHingeAngle;
    private Vector3 axe;
    private Vector3 pivot;

    void Awake()
    {
        if (grab == null)
            grab = GetComponent<XRGrabInteractable>();

        if (hinge == null)
            hinge = GetComponent<HingeJoint>();

        if (rb == null)
            rb = GetComponent<Rigidbody>();

        rotationRepos = transform.rotation;
        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        interactor = args.interactorObject;

        Transform hand = interactor.GetAttachTransform(grab);
        // Le repère de la charnière reste fixe pendant la traction, même si le solveur corrige le corps.
        axe = transform.TransformDirection(hinge.axis).normalized;
        pivot = hinge.connectedBody
            ? hinge.connectedBody.transform.TransformPoint(hinge.connectedAnchor)
            : hinge.connectedAnchor;
        initialGrabDirection = Vector3.ProjectOnPlane(hand.position - pivot, axe).normalized;

        initialLeverRotation = rb.rotation;
        // La rotation réelle au départ reste mesurable même si HingeJoint.angle est indéfini.
        Vector3 radialLocal = Vector3.Cross(hinge.axis, Mathf.Abs(hinge.axis.y) > .9f ? Vector3.forward : Vector3.up);
        initialHingeAngle = Vector3.SignedAngle(rotationRepos * radialLocal, initialLeverRotation * radialLocal, axe);
    }

    void FixedUpdate()
    {
        if (interactor == null)
            return;

        Transform hand = interactor.GetAttachTransform(grab);

        // Direction actuelle entre pivot et main
        Vector3 currentDirection = Vector3.ProjectOnPlane(
            hand.position - pivot, axe
        ).normalized;

        // Angle parcouru par la main
        float deltaAngle = Vector3.SignedAngle(
            initialGrabDirection,
            currentDirection,
            axe
        );

        // Angle désiré
        float targetAngle = initialHingeAngle + deltaAngle;

        // Respect des limites
        if (hinge.useLimits)
        {
            targetAngle = Mathf.Clamp(
                targetAngle,
                hinge.limits.min,
                hinge.limits.max
            );
        }

        AngleDemande = targetAngle;
        float appliedAngle = targetAngle - initialHingeAngle;

        // Rotation autour de l'axe du Hinge
        Quaternion targetRotation =
            Quaternion.AngleAxis(appliedAngle, axe)
            * initialLeverRotation;

        rb.MoveRotation(targetRotation);
    }

    void OnRelease(SelectExitEventArgs args)
    {
        interactor = null;
        AngleDemande = null;
    }

    void OnDestroy()
    {
        if (grab != null)
        {
            grab.selectEntered.RemoveListener(OnGrab);
            grab.selectExited.RemoveListener(OnRelease);
        }
    }
}
