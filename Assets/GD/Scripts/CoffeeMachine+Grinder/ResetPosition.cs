using UnityEngine;

public class ResetPosition : MonoBehaviour
{
    // Vector3 = une COPIE des coordonnées (x, y, z), contrairement à Transform
    // qui est une référence vers le composant vivant de l'objet.
    private Vector3 startPosition;
    private Quaternion startRotation;

    void Start()
    {
        startPosition = transform.position; // on mémorise la position de départ
        startRotation = transform.rotation;
    }

    void Update()
    {
        transform.position = startPosition; // on remet l'objet à sa position de départ
         transform.rotation = startRotation;
    }
}
