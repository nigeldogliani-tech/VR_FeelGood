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

        // Le socle vide remis dans le moulin est prêt si placé et vide
        bool isReady = MakeCoffee.drawerIsInPlace && MakeCoffee.drawerIsEmpty;

        // Détecte le retour à l'état socle en place et vide
        if (isReady && !wasReady)
        {
            crankScript.ResetCrank();
        }

        wasReady = isReady;
    }
}