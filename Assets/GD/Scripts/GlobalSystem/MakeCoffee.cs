using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class MakeCoffee : MonoBehaviour
{
    public bool isInPlaced = false;
    public bool cupIsPlaced = false;
    public bool isTamped = false;
    
    public GameObject mouture;// Le disque de mouture suit le contenu du filtre pendant le service.
    public bool cupIsEmpty = true;
    public bool isEmpty = true;
    public bool drawerIsEmpty = true;
    public bool drawerIsInPlace = true;

    [SerializeField] private FilterClickSFX filterRef;
    [SerializeField] private CoffeeMachineSFX CoffeeMachineSounds;
    [SerializeField] private CoffeeIsInPreparation coffeeIsInPreparation;
    [SerializeField] private TampSFX tampSFX;
    [SerializeField] private GameObject coffeeVisuelle;

    
    [SerializeField] private Slot slot;//[SerializeField] private CrankScript crankScript;
    [Header("Coffee Pouring")]
    [SerializeField] private Transform spoutPoint;
    [SerializeField] private GameObject coffeeStreamPrefab;

    private GameObject currentCoffeeStream;
    private bool isPouring = false;
    private Coroutine pouringCoroutine;

    [SerializeField] private InteractableObject currentCup;
    [SerializeField] private TutorialManager tutorialManager;

    public bool TryTransferCoffeeToFilter(InteractableObject socle,UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable filter)
    {
        if (socle == null || filter == null)
        {
            return false;
        }

        if (!socle.IsGrabbed || !filter.isSelected) // Les deux objets doivent être tenus.
        {
            return false;
        }

        if (drawerIsEmpty)// Le socle doit contenir du marc.
        {
            return false;
        }

        if (!isEmpty)// Le filtre doit être vide.
        {
            return false;
        }

        if (drawerIsInPlace)// Le socle doit avoir été retiré de la machine.
        {
            return false;
        }

        isEmpty = false;// Transfert du marc.
        if (mouture) mouture.SetActive(true);
        coffeeVisuelle.SetActive(false);
        drawerIsEmpty = true;
        return true;
    }

    public void SetCurrentCup(InteractableObject cup)
    { 
        if (isPouring && currentCup != cup)// La perte de la tasse interrompt la coulée et libère la machine.
            StopCoffeeFromLever();
        currentCup = cup;

        if (cup != null)
            tutorialManager.CompleteStep(5);
    }

    public void DrowerIsTake()
    {
        drawerIsInPlace = false;
    }

    public void DrowerIsNotTake()
    {
        drawerIsInPlace = true;
    }

    public void placedEnable()
    {
        isInPlaced = true;
        if (filterRef) filterRef.PlaySoundClick();
        tutorialManager.CompleteStep(4);
    }

    public void placedDisable()
    {
        isInPlaced = false;
    }

    public void startMachine()
    {
        StartCoffeeFromLever();


    }
    public void startGrind(float turnsRecept)
    {
        if (drawerIsInPlace == true && drawerIsEmpty == true)
        {
            if (turnsRecept == 3)
            {
                drawerIsEmpty = false;
                coffeeVisuelle.SetActive(true);
            }
        }
    }

    public void PutCoffeeInFilter()
    {
        if (drawerIsInPlace == false && drawerIsEmpty == false)
        {
            tutorialManager.CompleteStep(2);
            coffeeVisuelle.SetActive(false);
            Debug.Log("Complete");
            isEmpty = false;
            drawerIsEmpty = true;
            if (mouture)
            {
                mouture.SetActive(true);
            }

        }
    }

    public void StartCoffeeFromLever()
    {
        TryStartCoffeeFromLever();
    }

    public bool TryStartCoffeeFromLever() // Le levier confirme la manœuvre uniquement si la machine a accepté la recette.
    {
        if (isPouring)
            return false;

        if (!isInPlaced)
            return false;

        if (isEmpty || !isTamped)
            return false;

        if (!cupIsPlaced || currentCup == null)
            return false;

        if (spoutPoint == null || coffeeStreamPrefab == null)
            return false;

        CupState cupState = currentCup.GetComponentInChildren<CupState>();

        if (cupState == null)
        {
            return false;
        }

        if (!cupState.cupIsEmpty)
            return false;

        if (CoffeeMachineSounds == null)
        {
            return false;
        }

        if (coffeeIsInPreparation == null)
        {
            return false;
        }

        if (!coffeeIsInPreparation.BeginPreparation())// 1. VERROUILLAGE AVANT LE DÉBUT DU CAFÉ
        {
            return false;
        }

        tutorialManager.CompleteStep(6);

        isPouring = true;// 2. DÉMARRAGE DE LA PRÉPARATION
        isTamped = false;
        isEmpty = true;
        if (mouture) mouture.SetActive(false);

        CoffeeMachineSounds.PlaySoundMachine();

        float cycleDuration = CoffeeMachineSounds.SoundDuration;
        
        if (float.IsInfinity(cycleDuration) || float.IsNaN(cycleDuration) || cycleDuration <= 0f)// Un pitch audio nul ne doit jamais bloquer la machine.
            cycleDuration = 6f;

        
        currentCoffeeStream = Instantiate(coffeeStreamPrefab,spoutPoint.position, spoutPoint.rotation,spoutPoint );// 3. CRÉATION DU JET DE CAFÉ

        CoffeeStreamEffect streamEffect = currentCoffeeStream.GetComponent<CoffeeStreamEffect>();

        if (streamEffect != null)
            streamEffect.PlayStream();
        
        pouringCoroutine = StartCoroutine(FillCupOverTime(cupState, cycleDuration));// 4. REMPLISSAGE PROGRESSIF
        return true;
    }
    private IEnumerator FillCupOverTime(CupState cupState, float cycleDuration)
    {
        float elapsedTime = 0f;

        while (elapsedTime < cycleDuration && isPouring && cupState)
        {
            elapsedTime += Time.deltaTime;

            float fillAmount = Mathf.Clamp01(elapsedTime / cycleDuration);

            cupState.SetFillAmount(fillAmount);

            yield return null;
        }

        
        pouringCoroutine = null;// La machine est libérée avant le rendu de la vapeur, même si la tasse a disparu.
        StopCoffeeFromLever();
        if (!cupState)
            yield break;

        cupState.SetFillAmount(1f);
        cupState.cupIsEmpty = false;
        cupIsEmpty = false;
        if (currentCup)
        {
            currentCup.isFinalDrink = true;
            currentCup.itemID = "coffee";
        }

        cupState.MontrerVapeur();
    }

    public void StopCoffeeFromLever()// Une annulation et une fin normale rendent les mêmes prises XR.
    {
        if (pouringCoroutine != null)
        {
            StopCoroutine(pouringCoroutine);
            pouringCoroutine = null;
            if (currentCup && currentCup.TryGetComponent(out CupState tasse))
                tasse.SetFillAmount(0f);
        }

        isPouring = false;
        if (coffeeIsInPreparation)
            coffeeIsInPreparation.EndPreparation();

        if (currentCoffeeStream)
        {
            var stream = currentCoffeeStream.GetComponent<CoffeeStreamEffect>();
            if (stream) stream.StopStream();
            Destroy(currentCoffeeStream);
            currentCoffeeStream = null;
        }
    }
    private void OnDisable()
    {
        StopCoffeeFromLever();
    }
    public void Stamped()
    {
        if (isEmpty == false && isTamped == false)
        {
            if (tampSFX) tampSFX.PlaySoundTamp();
            isTamped = true;
            tutorialManager.CompleteStep(3);
        }
    }
}