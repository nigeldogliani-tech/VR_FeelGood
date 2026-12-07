using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [Header("Progression")]
    public int currentStep = 0;

    public GameObject[] tooltips;

    private void Start()
    {
        UpdateTutorial();
    }

    public void CompleteStep(int step)
    {
        if (step != currentStep)
            return;

        if (currentStep == 8)
        {
            currentStep = 0;
            Debug.Log("Tutoriel recommencé !");
        }
        else
        {
            currentStep++;
        }

        UpdateTutorial();
    }

    private void UpdateTutorial()
    {
        foreach (GameObject tooltip in tooltips)
        {
            tooltip.SetActive(false);
        }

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
