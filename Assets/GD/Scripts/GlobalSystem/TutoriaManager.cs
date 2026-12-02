using UnityEngine;


   

public class TutorialManager : MonoBehaviour
{
    public enum TutorialStep
    {
        GrindCoffee,
        GrabFilter,
        PutFilterInGrinder,
        TampCoffee,
        PutFilterInMachine,
        PutCupInMachine,
        ActivateLever,
        ServeCoffee,
        RingBell
    }

    [Header("Progression")]
    public int currentStep = 0;

    public GameObject[] tooltips;

    private void Start()
    {
        UpdateTutorial();
    }

    public void CompleteStep(TutorialStep step)
    {
        // Vérifie que c'est bien l'étape actuelle
        if ((int)step != currentStep)
            return;

        currentStep++;

        UpdateTutorial();
    }

    private void UpdateTutorial()
    {
        // Désactive tous les tooltips
        foreach (GameObject tooltip in tooltips)
        {
            tooltip.SetActive(false);
        }

        // Active le tooltip de l'étape actuelle
        if (currentStep < tooltips.Length)
        {
            tooltips[currentStep].SetActive(true);
        }
        else
        {
            Debug.Log("Tutoriel terminé !");
        }
    }
}
}
