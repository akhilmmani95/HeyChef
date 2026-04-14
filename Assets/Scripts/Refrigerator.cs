using UnityEngine;

public class Refrigerator : MonoBehaviour, IInteractable
{
    [Header("Ingredient Prefabs")]
    public GameObject vegetablePrefab;
    public GameObject cheesePrefab;
    public GameObject meatPrefab;

    // Spawn offset so ingredient appears above the fridge
    public Vector3 spawnOffset = new Vector3(0, 1.5f, 0);

    public void Interact(PlayerController player)
    {
        if (player.IsHolding) return;  // hands full

        // Cycle: player picks the type they want by standing near the fridge
        // For simplicity: randomly give one. Alternatively you could show a UI picker.
        // Design decision: give a random ingredient each time.
        GameObject[] prefabs = { vegetablePrefab, cheesePrefab, meatPrefab };
        int idx = Random.Range(0, prefabs.Length);
        GameObject prefab = prefabs[idx];

        if (prefab == null) return;

        GameObject obj = Instantiate(prefab, transform.position + spawnOffset, Quaternion.identity);
        var ingredient = obj.GetComponent<Ingredient>();
        if (ingredient != null)
            player.TryPickup(ingredient);
    }
}
