
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class LeverScript : MonoBehaviour
{
    public HingeJoint leverJoint;
    public float activationAngle = 35f;

    [SerializeField] private MakeCoffee MakeCoffee;
    [SerializeField] private CoffeeMachineSFX CoffeeMachineSounds;

    [SerializeField] private AudioSource leverAudioSource;
    [SerializeField] private AudioClip leverSound;

    [SerializeField] private float vibrationAmplitude = 0.7f;
    [SerializeField] private float vibrationDuration = 0.15f;

    private bool activated = false;
    private XRBaseInputInteractor interactor;

    private XRGrabInteractable grabInteractable;
    private LeverVRController controleur;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        controleur = GetComponent<LeverVRController>();

        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnGrab);
            grabInteractable.selectExited.AddListener(OnRelease);
        }
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        interactor = args.interactorObject as XRBaseInputInteractor;
    }

    void OnRelease(SelectExitEventArgs args)
    {
        interactor = null;
    }

    void Update()
    {
        if (leverJoint == null || MakeCoffee == null)
            return;

        bool piloteParLaMain = controleur && controleur.isActiveAndEnabled;
        float? angleMain = piloteParLaMain ? controleur.AngleDemande : null;
        float angle = Mathf.Abs(angleMain ?? leverJoint.angle);

        // À 90°, on valide la consigne bornée de la main. Le ressort peut retenir le corps
        // quelques degrés en retrait même quand la main lui demande toute la course.
        bool aLaButee = angle + .05f >= activationAngle;
        if (aLaButee && !activated && (!piloteParLaMain || angleMain.HasValue))
        {
            activated = true;
            if (!MakeCoffee.TryStartCoffeeFromLever())
                return;

            if (interactor != null)
            {
                interactor.SendHapticImpulse(
                    vibrationAmplitude,
                    vibrationDuration
                );
            }

            if (leverAudioSource != null && leverSound != null)
            {
                leverAudioSource.PlayOneShot(leverSound);
            }

        }
        // Réarme le levier dès qu'il revient sous la zone de déclenchement.
        if (angle <= Mathf.Max(0f, activationAngle - 8f) && activated)
        {
            activated = false;
        }
    }
    private void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnGrab);
            grabInteractable.selectExited.RemoveListener(OnRelease);
        }
    }
}
