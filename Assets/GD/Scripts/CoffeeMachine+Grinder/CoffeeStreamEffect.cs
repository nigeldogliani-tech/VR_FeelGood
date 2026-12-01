using UnityEngine;

public class CoffeeStreamEffect : MonoBehaviour
{
    private ParticleSystem[] particles;

    private void Awake()
    {
        particles = GetComponentsInChildren<ParticleSystem>(true);

        // Empêche les particules de démarrer spontanément.
        foreach (ParticleSystem ps in particles)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    public void PlayStream()
    {
        foreach (ParticleSystem ps in particles)
        {
            ps.Play();
        }
    }

    public void StopStream()
    {
        foreach (ParticleSystem ps in particles)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
