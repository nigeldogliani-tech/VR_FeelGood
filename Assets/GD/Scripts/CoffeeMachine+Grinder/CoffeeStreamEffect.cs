using UnityEngine;

public class CoffeeStreamEffect : MonoBehaviour
{
    private ParticleSystem[] particles;
    private Renderer[] streamRenderers;

    private void Awake()
    {
        particles = GetComponentsInChildren<ParticleSystem>(true);
        streamRenderers = GetComponentsInChildren<Renderer>(true);

        // Cache les visuels au démarrage
        foreach (Renderer rend in streamRenderers)
        {
            rend.enabled = false;
        }

        // Empêche les particules de démarrer spontanément
        foreach (ParticleSystem ps in particles)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    public void PlayStream()
    {
        // Affiche le jet et les autres visuels
        foreach (Renderer rend in streamRenderers)
        {
            rend.enabled = true;
        }

        // Lance la fumée
        foreach (ParticleSystem ps in particles)
        {
            ps.Play(true);
        }
    }

    public void StopStream()
    {
        // Arrête et efface les particules
        foreach (ParticleSystem ps in particles)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        // Cache les visuels
        foreach (Renderer rend in streamRenderers)
        {
            rend.enabled = false;
        }
    }
}
