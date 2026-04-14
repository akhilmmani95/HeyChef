using UnityEngine;

public class TrashCan : MonoBehaviour, IInteractable
{
    public void Interact(PlayerController player)
    {
        if (!player.IsHolding)
        {
            Debug.Log("Nothing to trash!");
            return;
        }
        player.DropIngredient();
    }
}
