using UnityEngine;

public class CupHitSFX : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private AudioSource audioSource;

    [Header("Filtrage des collisions")]
    [SerializeField] private LayerMask ignoredLayers;
    [SerializeField] private float minimumImpactSpeed = 0.5f;
    [SerializeField] private float soundCooldown = 0.15f;

    private float lastSoundTime;

    private void OnCollisionEnter(Collision collision)
    {
        // Ignore les collisions avec les layers sélectionnés
        int otherLayer = collision.collider.gameObject.layer;

        if ((ignoredLayers.value & (1 << otherLayer)) != 0)
            return;

        // Ignore les impacts trop faibles
        if (collision.relativeVelocity.magnitude < minimumImpactSpeed)
            return;

        // Évite les sons trop rapprochés
        if (Time.time - lastSoundTime < soundCooldown)
            return;

        if (audioSource == null)
            return;

        lastSoundTime = Time.time;

        audioSource.Play();
    }
}
