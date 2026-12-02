
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class HandbellSound : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private XRGrabInteractable grabInteractable;

    [Header("Shake Settings")]
    [SerializeField] private float shakeThreshold = 180f;
    [SerializeField] private float stopDelay = 0.15f;

    private Quaternion previousRotation;
    private float lastMovementTime;

    private void Start()
    {
        previousRotation = transform.rotation;
        audioSource.loop = true;
        audioSource.Stop();
    }

    private void Update()
    {
        float rotationSpeed =
            Quaternion.Angle(previousRotation, transform.rotation)
            / Time.deltaTime;

        previousRotation = transform.rotation;

        if (!grabInteractable.isSelected)
        {
            audioSource.Stop();
            return;
        }

        if (rotationSpeed > shakeThreshold)
        {
            lastMovementTime = Time.time;

            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }

        if (audioSource.isPlaying &&
            Time.time - lastMovementTime > stopDelay)
        {
            audioSource.Stop();
        }
    }
}
