using UnityEngine;

public class BagSystem : MonoBehaviour
{
    [SerializeField] private GameObject[] bags;
    private int bagIndex;

    [SerializeField] private bool useBagAppearence;
    private void Start()
    {
        // Disables all the bags at first
        foreach (var bag in bags)
        {
            bag.gameObject.SetActive(false);
        }
    }

    // Makes 1 bag appear each time player triggers with a falling object
    // will be called from player script instide OntriggerEnter2D 
    public void BagAppear()
    {
        if(bagIndex < bags.Length && useBagAppearence == true)
        {
            bags[bagIndex].gameObject.SetActive(true);
            bagIndex++;
        }
    }


    
}
