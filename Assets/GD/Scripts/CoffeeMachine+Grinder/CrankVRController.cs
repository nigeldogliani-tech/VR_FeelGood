using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class CrankVRController : MonoBehaviour
{
    public XRGrabInteractable grab;
    public HingeJoint hinge;
    public Rigidbody rb;

    [Header("Grab Line")]
    public Transform rodStart;
    public Transform rodEnd;

    private IXRSelectInteractor interactor;

    private Vector3 initialGrabDirection;
    private Quaternion initialLeverRotation;

    // Angle suivi par le script lui-même (0 = pose de départ dans la scène)
    private float currentAngle;
    // Valeur de currentAngle au moment de la saisie
    private float initialAngle;

    void Awake()
    {
        if (grab == null)
            grab = GetComponent<XRGrabInteractable>();

        if (hinge == null)
            hinge = GetComponent<HingeJoint>();

        if (rb == null)
            rb = GetComponent<Rigidbody>();

        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        interactor = args.interactorObject;

        Transform hand = interactor.GetAttachTransform(grab);

        Vector3 axis = transform.TransformDirection(hinge.axis).normalized;
        Vector3 pivot = transform.TransformPoint(hinge.anchor);

        // Direction du point de grab depuis le pivot
        initialGrabDirection = Vector3.ProjectOnPlane(hand.position - pivot, axis).normalized;

        initialLeverRotation = rb.rotation;
        initialAngle = currentAngle;
    }

    public void TriggerHaptic(float amplitude, float duration)
    {
        XRBaseInputInteractor inputInteractor = interactor as XRBaseInputInteractor;

        if (inputInteractor != null)
        {
            inputInteractor.SendHapticImpulse(amplitude, duration);
        }
    }

    void FixedUpdate()
    {
        if (interactor == null)
            return;

        Transform hand = interactor.GetAttachTransform(grab);

        Vector3 axis = transform.TransformDirection(hinge.axis).normalized;
        Vector3 pivot = transform.TransformPoint(hinge.anchor);

        // Direction actuelle entre pivot et main
        Vector3 currentDirection = Vector3.ProjectOnPlane(hand.position - pivot, axis).normalized;

        // Angle parcouru par la main depuis la saisie
        float deltaAngle = Vector3.SignedAngle(initialGrabDirection, currentDirection, axis);

        // Angle désiré
        float targetAngle = initialAngle + deltaAngle;

        // Respect des limites
        if (hinge.useLimits)
            targetAngle = Mathf.Clamp(targetAngle, hinge.limits.min, hinge.limits.max);

        currentAngle = targetAngle;
        float appliedAngle = currentAngle - initialAngle;

        // Rotation autour de l'axe du Hinge
        Quaternion targetRotation = Quaternion.AngleAxis(appliedAngle, axis) * initialLeverRotation;

        // Sécurité : on n'envoie jamais un NaN au Rigidbody
        if (float.IsNaN(targetRotation.x) || float.IsNaN(targetRotation.y) ||
            float.IsNaN(targetRotation.z) || float.IsNaN(targetRotation.w))
            return;

        rb.MoveRotation(targetRotation);
    }

    void OnRelease(SelectExitEventArgs args)
    {
        interactor = null;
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