using UnityEngine;


public class MakeCoffee : MonoBehaviour
{
    public bool isInPlaced = false;
    public bool cupIsPlaced = false;
    public bool isTamped = false;
    public bool cupIsEmpty = true;
    public bool isEmpty = true;

    [SerializeField] private FilterClickSFX filterRef;
    [SerializeField] private CoffeeMachineSFX CoffeeMachineSounds;
    [SerializeField] private CoffeeIsInPreparation coffeeIsInPreparation;
    [SerializeField] private TampSFX tampSFX;
    

    //[SerializeField] private CrankScript crankScript;
    [SerializeField] private Slot slot;

    [SerializeField] private InteractableObject currentCup;

    public void SetCurrentCup(InteractableObject cup)
    {
        currentCup = cup;

        if (cup != null)
        {
            cupIsPlaced = true;
            cupIsEmpty = true;

            Debug.Log("Nouvelle tasse enregistrée : tasse vide et placée.");
        }
        else
        {
            cupIsPlaced = false;

            Debug.Log("Tasse retirée.");
        }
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
        Debug.Log("Tentative extraction : " +
            "isInPlaced=" + isInPlaced +
            ", isTamped=" + isTamped +
            ", cupIsPlaced=" + cupIsPlaced +
            ", cupIsEmpty=" + cupIsEmpty);

        if (isInPlaced && isTamped && cupIsPlaced && cupIsEmpty)
        {
            if (CoffeeMachineSounds != null)
            {
                CoffeeMachineSounds.PlaySoundMachine();
            }

            if (coffeeIsInPreparation != null)
            {
                coffeeIsInPreparation.DesableRigidbodyOfCupLeverAndFilter();
            }

            cupIsEmpty = false;
            isEmpty = true;
            isTamped = false;

            CreateCoffee();

            Debug.Log("Extraction lancée !");
        }
        else
        {
            Debug.LogWarning("Extraction refusée : une ou plusieurs conditions ne sont pas remplies.");
        }
    }

    public void startGrind(float turnsRecept)
    {
        if (isInPlaced == true && isEmpty == true)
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
                isEmpty = false;
            }
        }
    }
    public void Stamped()
    {
        if (isEmpty  == false && isTamped == false)
        {
            tampSFX.PlaySoundTamp();
            isTamped = true;
            Debug.Log("is Stamped");
        }
    }

    public void CreateCoffee()
    {
        if (currentCup == null)
        {
            Debug.LogWarning("Aucune tasse trouvée !");
            return;
        }

        // Récupération du composant CupState
        CupState cupState = currentCup.GetComponent<CupState>();

        if (cupState != null)
        {
            cupState.cupIsEmpty = false;
        }

        // Transformation en boisson finale
        currentCup.isFinalDrink = true;
        currentCup.itemID = "coffee";

        Debug.Log("La tasse contient maintenant un café !");
    }
}
