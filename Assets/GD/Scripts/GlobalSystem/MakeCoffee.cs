using System.Collections;
using UnityEngine;

public class MakeCoffee : MonoBehaviour
{
    public bool isInPlaced = false;
    public bool cupIsPlaced = false;
    public bool isTamped = false;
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

    public void SetCurrentCup(InteractableObject cup)
    {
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
        filterRef.PlaySoundClick();
    }

    public void placedDisable()
    {
        isInPlaced = false;
        Debug.Log("is not place");
    }

    public void startMachine()
    {
        if (isInPlaced == true && isTamped == true)
        {
            if (cupIsPlaced == true && cupIsEmpty == true)
            {
                if (CoffeeMachineSounds != null)
                {
                    CoffeeMachineSounds.PlaySoundMachine();
                }

                coffeeIsInPreparation.DesableRigidbodyOfCupLeverAndFilter();

                cupIsEmpty = false;
                isEmpty = true;
                isTamped = false;

                Debug.Log("is Start");
            }
        }
    }
    public void startGrind(float turnsRecept)
    {
        if (drawerIsInPlace = true && drawerIsEmpty == true)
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
        if (drawerIsInPlace = false && drawerIsEmpty == false)
        {
            isEmpty = false;
        }
    }

    public void StartCoffeeFromLever()
    {
        Debug.Log("[Coffee] Tentative de démarrage.");

        if (isPouring)
        {
            Debug.Log("[Coffee] Bloqué : déjà en train de verser.");
            return;
        }

        if (!isInPlaced)
        {
            Debug.Log("[Coffee] Bloqué : porte-filtre non installé.");
            return;
        }

        if (!isTamped)
        {
            Debug.Log("[Coffee] Bloqué : café non tassé.");
            return;
        }

        if (!cupIsPlaced || currentCup == null)
        {
            Debug.Log("[Coffee] Bloqué : aucune tasse détectée.");
            return;
        }

        if (spoutPoint == null)
        {
            Debug.Log("[Coffee] Bloqué : SpoutPoint manquant.");
            return;
        }

        if (coffeeStreamPrefab == null)
        {
            Debug.Log("[Coffee] Bloqué : CoffeeStreamPrefab manquant.");
            return;
        }

        CupState cupState = currentCup.GetComponentInChildren<CupState>();

        if (cupState == null)
        {
            Debug.Log("[Coffee] Bloqué : CupState absent de la tasse.");
            return;
        }

        if (!cupState.cupIsEmpty)
        {
            Debug.Log("[Coffee] Bloqué : la tasse n'est pas vide.");
            return;
        }

        if (CoffeeMachineSounds == null)
        {
            Debug.LogError("[Coffee] CoffeeMachineSFX manquant !");
            return;
        }

        Debug.Log("[Coffee] Toutes les conditions sont validées !");

        isPouring = true;
        isTamped = false;
        isEmpty = true;

        CoffeeMachineSounds.PlaySoundMachine();

        float cycleDuration = CoffeeMachineSounds.SoundDuration;

        Debug.Log("[Coffee] Durée du cycle : " + cycleDuration + " secondes.");

        currentCoffeeStream = Instantiate(coffeeStreamPrefab,spoutPoint.position,spoutPoint.rotation,spoutPoint);

        CoffeeStreamEffect streamEffect =currentCoffeeStream.GetComponent<CoffeeStreamEffect>();

        if (streamEffect != null)
        {
            streamEffect.PlayStream();
        }
        else
        {
            Debug.LogWarning("[Coffee] CoffeeStreamEffect absent du prefab !");
        }

        Debug.Log("[Coffee] Jet instancié.");

        pouringCoroutine = StartCoroutine(FillCupOverTime(cupState, cycleDuration));
    }
private IEnumerator FillCupOverTime(CupState cupState, float cycleDuration)
{
    float elapsedTime = 0f;

    while (elapsedTime < cycleDuration && isPouring)
    {
        elapsedTime += Time.deltaTime;

        float fillAmount = Mathf.Clamp01(elapsedTime / cycleDuration);

        cupState.SetFillAmount(fillAmount);

        yield return null;
    }

    if (isPouring)
    {
        cupState.SetFillAmount(1f);

        cupState.cupIsEmpty = false;
        cupIsEmpty = false;

        if (currentCup != null)
        {
            currentCup.isFinalDrink = true;
            currentCup.itemID = "coffee";
        }

        Debug.Log("[Coffee] Tasse remplie et final drink.");

        StopCoffeeFromLever();
    }
}


public void StopCoffeeFromLever()
{
    isPouring = false;

    if (currentCoffeeStream != null)
    {
        CoffeeStreamEffect streamEffect = currentCoffeeStream.GetComponent<CoffeeStreamEffect>();

        if (streamEffect != null)
        {
            streamEffect.StopStream();
        }

        Destroy(currentCoffeeStream);
        currentCoffeeStream = null;
    }

    pouringCoroutine = null;

    Debug.Log("[Coffee] Cycle terminé. Jet supprimé.");
}

public void Stamped()
    {
        if (isEmpty == false && isTamped == false)
        {
            tampSFX.PlaySoundTamp();
            isTamped = true;
            Debug.Log("is Stamped");
        }
    }
}