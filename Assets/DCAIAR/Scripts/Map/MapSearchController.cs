
using UnityEngine;
using TMPro;

public class MapSearchController : MonoBehaviour
{
    [Header("Search UI")]
    [SerializeField] private TMP_InputField searchInput;

    private void Start()
    {
        if (searchInput == null)
        {
            Debug.LogError("Map Search: Search Input is not assigned.");
            return;
        }

        searchInput.onSubmit.AddListener(OnSearchSubmitted);
    }

    private void OnSearchSubmitted(string query)
    {
        string searchQuery = query.Trim();

        if (string.IsNullOrEmpty(searchQuery))
            return;

        SubmitSearch(searchQuery);
    }

    private void SubmitSearch(string query)
    {
        Debug.Log("Map search submitted: " + query);

        // Actual location and animal searching
        // will be connected to the map provider.
    }

    private void OnDestroy()
    {
        if (searchInput != null)
            searchInput.onSubmit.RemoveListener(OnSearchSubmitted);
    }
}
