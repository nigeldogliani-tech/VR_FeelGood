using UnityEngine;

public class FillWhitCoffeeGrinder : MonoBehaviour
{
    [SerializeField] private MakeCoffee makeCoffee;
    [SerializeField] private GameObject filter;

    public void OnTriggerEnter(Collider other)
    {
        if (other == filter)
        {
            makeCoffee.PutCoffeeInFilter();
        }
    }
}
