
using UnityEngine;

public class AnimalCollectionManager : MonoBehaviour
{
    [Header("Animal Cards")]
    [SerializeField] private GameObject[] animalCards;
    [SerializeField] private GameObject[] ownedAnimalCards;
    [SerializeField] private GameObject[] inProgressAnimalCards;

    private void Start()
    {
        ShowAll();
    }

    public void ShowAll()
    {
        SetCards(animalCards);
    }

    public void ShowOwned()
    {
        SetCards(ownedAnimalCards);
    }

    public void ShowInProgress()
    {
        SetCards(inProgressAnimalCards);
    }

    private void SetCards(GameObject[] cardsToShow)
    {
        foreach (GameObject card in animalCards)
        {
            if (card != null)
                card.SetActive(false);
        }

        foreach (GameObject card in cardsToShow)
        {
            if (card != null)
                card.SetActive(true);
        }
    }
}