using UnityEngine;

public class CrankResetManager : MonoBehaviour
{
    [SerializeField] private MakeCoffee MakeCoffee;
    [SerializeField] private CrankScript crankScript;

    private bool wasReady;

    void Update()
    {
        if (MakeCoffee == null || crankScript == null)
            return;

        // Un filtre est prêt si placé et vide
        bool isReady = MakeCoffee.isInPlaced && MakeCoffee.isEmpty;

        // Détecte le retour à l'état filtre placé et vide
        if (isReady && !wasReady)
        {
            crankScript.ResetCrank();
        }

        wasReady = isReady;
    }
}