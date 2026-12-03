using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Assemble les références dans Nigel en utilisant les dimensions importées par Unity.
public static class AssemblerNigel
{
    static GameObject Modele(string nom) => AssetDatabase.LoadAssetAtPath<GameObject>(
        AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets(nom+" t:GameObject", new[]{"Assets/GD"})
        .First(g => System.IO.Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(g)) == nom)));

    public static void Construire()
    {
        var scene = EditorSceneManager.OpenScene("Assets/GD/Scenes/ScenesTests/Scene_Nigel.unity");
        var murs = Object.FindObjectsByType<ObjectRecoveryZone>(FindObjectsSortMode.None);
        var sol = murs.Single(m => m.name=="recoveryWall6").GetComponent<BoxCollider>();
        var limites = sol.bounds;
        foreach (var m in murs) limites.Encapsulate(m.GetComponent<BoxCollider>().bounds);
        var centre = sol.transform.InverseTransformPoint(limites.center);
        var taille = sol.transform.InverseTransformVector(limites.size);
        sol.center = new Vector3(centre.x,sol.center.y,centre.z);
        sol.size = new Vector3(Mathf.Abs(taille.x),sol.size.y,Mathf.Abs(taille.z));
        foreach (var m in murs) if (m.gameObject!=sol.gameObject) Object.DestroyImmediate(m.gameObject);

        foreach (string nom in new[]{"sonette","cupRecip","Tamper","manche"})
            GameObject.Find(nom).AddComponent<RetourOrigine>();

        var support = GameObject.Find("Cube (1)").GetComponent<Collider>().bounds;
        var meuble = (GameObject)PrefabUtility.InstantiatePrefab(Modele("Armoire"));
        meuble.transform.position = new Vector3(support.center.x,support.max.y,support.center.z);
        // Une largeur de 1,2 m laisse la place à six tasses de front.
        meuble.transform.localScale = new Vector3(2,1.3f,1);
        foreach (var panneau in meuble.GetComponentsInChildren<MeshFilter>())
            panneau.gameObject.AddComponent<BoxCollider>();
        var stock = meuble.AddComponent<ArmoireTasses>();
        stock.tasse = Modele("Cup");
        Object.FindFirstObjectByType<CustomerManager>().armoire = stock;
        foreach(var tasse in Object.FindObjectsByType<CupState>(FindObjectsSortMode.None))
            Object.DestroyImmediate(tasse.gameObject);
        var chemin = AssetDatabase.GetAssetPath(stock.tasse);
        var prefab = PrefabUtility.LoadPrefabContents(chemin);
        prefab.GetComponent<CupState>().vapeur = Modele("Vapeur");
        PrefabUtility.SaveAsPrefabAsset(prefab,chemin);
        PrefabUtility.UnloadPrefabContents(prefab);

        var levier = GameObject.Find("pivot 1").GetComponent<HingeJoint>();
        var butees = levier.limits;
        butees.max = 75;
        levier.limits = butees;
        var prise = levier.GetComponent<XRGrabInteractable>();
        prise.trackPosition = false;
        prise.trackRotation = false;
        prise.trackScale = false;
        foreach(var composant in new Object[]{levier,prise,meuble.transform})
            PrefabUtility.RecordPrefabInstancePropertyModifications(composant);
        if (!EditorSceneManager.SaveScene(scene)) throw new System.Exception("Sauvegarde impossible");
        Debug.Log("Nigel assemble");
    }
}
