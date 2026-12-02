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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
