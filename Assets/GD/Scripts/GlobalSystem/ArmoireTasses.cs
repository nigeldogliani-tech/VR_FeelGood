using System.Linq;
using UnityEngine;
using System.Collections.Generic;

// Répartit le stock quotidien sur les deux niveaux du meuble.
public class ArmoireTasses : MonoBehaviour
{
    public GameObject tasse;
    readonly List<GameObject> stock = new();
    public void Remplir(int nombre)
    {
        foreach (var ancienne in stock) if (ancienne) Destroy(ancienne);
        stock.Clear();
        int colonnes = Mathf.Max(1, Mathf.CeilToInt(nombre / 2f));
        for (int i = 0; i < nombre; i++)
        {
            float x = ((i % colonnes + .5f) / colonnes - .5f) * .60f;
            var place = transform.TransformPoint(new Vector3(x, i < colonnes ? .021f : .251f, 0));
            var objet = Instantiate(tasse, place, Quaternion.LookRotation(Vector3.ProjectOnPlane(transform.forward, Vector3.up), Vector3.up));
            // Le rendu donne le vrai fond de la tasse. Les colliders du liquide dépassent sous le modèle.
            var corps = objet.GetComponent<Rigidbody>();
            corps.isKinematic = true; // La prise XR réactive la physique dès la première saisie.
            var forme = objet.GetComponentsInChildren<MeshRenderer>()
                .Where(r => r.enabled).Select(r => r.bounds).Aggregate((a,b) => { a.Encapsulate(b); return a; });
            objet.transform.position += place - new Vector3(forme.center.x, forme.min.y, forme.center.z);
            objet.AddComponent<RetourOrigine>();
            stock.Add(objet);
        }
    }
}
