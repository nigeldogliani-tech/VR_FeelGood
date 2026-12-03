using System.Collections;
using UnityEngine;

public class MakeCoffee : MonoBehaviour
{
    public bool isInPlaced = false;
    public bool cupIsPlaced = false;
    public bool isTamped = false;
    // Le disque de mouture suit le contenu du filtre pendant le service.
    public GameObject mouture;
    public bool cupIsEmpty = true;
    public bool isEmpty = true;
    public bool drawerIsEmpty = true;
    public bool drawerIsInPlace = true;

    [SerializeField] private FilterClickSFX filterRef;
    [SerializeField] private CoffeeMachineSFX CoffeeMachineSounds;
    [SerializeField] private CoffeeIsInPreparation coffeeIsInPreparation;
    [SerializeField] private TampSFX tampSFX;

    //[SerializeField] private CrankScript crankScript;
    [SerializeField] private Slot slot;

    [Header("Coffee Pouring")]
    [SerializeField] private Transform spoutPoint;
    [SerializeField] private GameObject coffeeStreamPrefab;

    private GameObject currentCoffeeStream;
    private bool isPouring = false;
    private Coroutine pouringCoroutine;

    [SerializeField] private InteractableObject currentCup;
    public bool TryTransferCoffeeToFilter(
        InteractableObject socle,
        UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable filter)
    {
        if (socle == null || filter == null)
        {
            Debug.LogWarning("[Coffee] Socle ou filtre manquant !");
            return false;
        }

        // Les deux objets doivent être tenus.
        if (!socle.IsGrabbed || !filter.isSelected)
        {
            Debug.Log("[Coffee] Les deux objets ne sont pas attrapés.");
            return false;
        }

        // Le socle doit contenir du marc.
        if (drawerIsEmpty)
        {
            Debug.Log("[Coffee] Le socle est vide !");
            return false;
        }

        // Le filtre doit être vide.
        if (!isEmpty)
        {
            Debug.Log("[Coffee] Le filtre contient déjà du marc !");
            return false;
        }

        // Le socle doit avoir été retiré de la machine.
        if (drawerIsInPlace)
        {
            Debug.Log("[Coffee] Le socle est encore dans la machine !");
            return false;
        }

        // Transfert du marc.
        isEmpty = false;
        if (mouture) mouture.SetActive(true);
        drawerIsEmpty = true;

        Debug.Log("[Coffee] Transfert du marc réussi !");
        Debug.Log("[Coffee] isEmpty = " + isEmpty);
        Debug.Log("[Coffee] drawerIsEmpty = " + drawerIsEmpty);

        return true;
    }



    public void SetCurrentCup(InteractableObject cup)
    {
        // La perte de la tasse interrompt la coulée et libère la machine.
        if (isPouring && currentCup != cup)
            StopCoffeeFromLever();
        currentCup = cup;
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
        Debug.Log("is place");
        if (filterRef) filterRef.PlaySoundClick();
    }

    public void placedDisable()
    {
        isInPlaced = false;
        Debug.Log("is not place");
    }

    public void startMachine()
    {
        StartCoffeeFromLever();
    }
    public void startGrind(float turnsRecept)
    {
        if (drawerIsInPlace == true && drawerIsEmpty == true)
        {
            if (turnsRecept == 1)
            {
                Debug.Log("is Start in 1");
            }
            else if (turnsRecept == 2)
            {
                Debug.Log("is Start in 2");
            }
            else if (turnsRecept == 3)
            {
                Debug.Log("is Start in 3");
                drawerIsEmpty = false;
            }
        }
    }

    public void PutCoffeeInFilter()
    {
        if (drawerIsInPlace == false && drawerIsEmpty == false)
        {
            isEmpty = false;
            drawerIsEmpty = true;
            if (mouture) mouture.SetActive(true);
        }
    }


    public void StartCoffeeFromLever()
    {
        TryStartCoffeeFromLever();
    }

    // Le levier confirme la manœuvre uniquement si la machine a accepté la recette.
    public bool TryStartCoffeeFromLever()
    {
        Debug.Log("[Coffee] Tentative de démarrage.");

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
            Debug.LogWarning("[Coffee] CupState absent !");
            return false;
        }

        if (!cupState.cupIsEmpty)
            return false;

        if (CoffeeMachineSounds == null)
        {
            Debug.LogError("[Coffee] CoffeeMachineSFX manquant !");
            return false;
        }

        if (coffeeIsInPreparation == null)
        {
            Debug.LogError("[Coffee] CoffeeIsInPreparation manquant !");
            return false;
        }

        // 1. VERROUILLAGE AVANT LE DÉBUT DU CAFÉ
        if (!coffeeIsInPreparation.BeginPreparation())
        {
            Debug.LogWarning("[Coffee] Impossible de verrouiller les objets !");
            return false;
        }

        // 2. DÉMARRAGE DE LA PRÉPARATION
        isPouring = true;
        isTamped = false;
        isEmpty = true;
        if (mouture) mouture.SetActive(false);

        CoffeeMachineSounds.PlaySoundMachine();

        float cycleDuration = CoffeeMachineSounds.SoundDuration;
        // Un pitch audio nul ne doit jamais bloquer la machine.
        if (float.IsInfinity(cycleDuration) || float.IsNaN(cycleDuration) || cycleDuration <= 0f)
            cycleDuration = 6f;

        Debug.Log("[Coffee] Durée : " + cycleDuration);

        // 3. CRÉATION DU JET DE CAFÉ
        currentCoffeeStream = Instantiate(
            coffeeStreamPrefab,
            spoutPoint.position,
            spoutPoint.rotation,
            spoutPoint
        );

        CoffeeStreamEffect streamEffect =
            currentCoffeeStream.GetComponent<CoffeeStreamEffect>();

        if (streamEffect != null)
            streamEffect.PlayStream();

        // 4. REMPLISSAGE PROGRESSIF
        pouringCoroutine = StartCoroutine(FillCupOverTime(cupState, cycleDuration));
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

        // La machine est libérée avant le rendu de la vapeur, même si la tasse a disparu.
        pouringCoroutine = null;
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

    // Une annulation et une fin normale rendent les mêmes prises XR.
    public void StopCoffeeFromLever()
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
            Debug.Log("is Stamped");
        }
    }
}