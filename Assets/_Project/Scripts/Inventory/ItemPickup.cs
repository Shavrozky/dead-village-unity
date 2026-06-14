using UnityEngine;

public class ItemPickup : MonoBehaviour, IInteractable
{
    [Header("Item Settings")]
    [SerializeField] private string itemName = "Unknown Item";
    [SerializeField] private string interactionText = "Pick Up";

    public string GetInteractionText()
    {
        return $"{interactionText} {itemName}";
    }

    public void Interact()
    {
        Debug.Log($"Picked up: {itemName}");
        Destroy(gameObject);
    }
}