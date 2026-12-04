using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class OrderButton : MonoBehaviour
{
    [SerializeField] private Slot deliverySlot;
    [SerializeField] private CustomerManager customerManager;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip successSound;
    [SerializeField] private AudioClip errorSound;
    [SerializeField] private TutorialManager tutorialManager;

    private XRGrabInteractable grabInteractable;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();

        if (grabInteractable == null)
        {
            Debug.LogError("Pas de XRGrabInteractable sur bouton");
            return;
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        grabInteractable.selectEntered.AddListener(OnButtonGrabbed);
    }

    private void OnButtonGrabbed(UnityEngine.XR.Interaction.Toolkit.SelectEnterEventArgs args)
    {
        // Vérifie si le slot est assigné
        if (deliverySlot == null)
        {
            Debug.LogWarning("Delivery Slot non assigné !");
            return;
        }

        // Si aucun objet n'est présent, ne fait rien
        if (!deliverySlot.HasObject)
        {
            Debug.Log("Aucun objet sur le slot : aucune réaction.");
            return;
        }

        // Vérifie la commande uniquement si un objet est présent
        bool orderValidated = deliverySlot.ValidateCurrentOrder();

        if (orderValidated)
        {
            PlaySuccessSound();
            tutorialManager.CompleteStep(8);
        }
        else
        {
            PlayErrorSound();

            if (customerManager != null)
            {
                customerManager.ShowWrongDrinkFeedback();
            }
            else
            {
                Debug.LogWarning("CustomerManager non assigné !");
            }
        }
    }

    private void PlaySuccessSound()
    {
        if (audioSource != null && successSound != null)
        {
            audioSource.PlayOneShot(successSound);
        }
        else
        {
            Debug.LogWarning("AudioSource ou SuccessSound manquant !");
        }
    }

    private void PlayErrorSound()
    {
        if (audioSource != null && errorSound != null)
        {
            audioSource.PlayOneShot(errorSound);
        }
        else
        {
            Debug.LogWarning("AudioSource ou ErrorSound manquant !");
        }
    }

    private void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnButtonGrabbed);
        }
    }
}
