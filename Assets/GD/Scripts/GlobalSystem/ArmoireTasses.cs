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
            var objet = Instantiate(tasse, place, transform.rotation);
            Physics.SyncTransforms();
            // Le centre du collider peut être décalé par rapport au pivot du prefab.
            Bounds empreinte = default;
            bool premier = true;
            foreach (var c in objet.GetComponentsInChildren<Collider>())
            {
                if (c.isTrigger || !c.enabled) continue;
                if (premier) empreinte = c.bounds;
                else empreinte.Encapsulate(c.bounds);
                premier = false;
            }
            if (!premier) objet.transform.position += place - new Vector3(empreinte.center.x, empreinte.min.y, empreinte.center.z);
            objet.AddComponent<RetourOrigine>();
            stock.Add(objet);
        }
    }
}
