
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

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();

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

        float angle = Mathf.Abs(leverJoint.angle);

        // LEVER PULLED
        if (angle >= activationAngle && !activated)
        {
            activated = true;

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

            MakeCoffee.StartCoffeeFromLever();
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
