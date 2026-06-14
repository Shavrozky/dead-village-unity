
using UnityEngine;

public class ReadableNote : MonoBehaviour, IInteractable
{
    [Header("Note Settings")]
    [SerializeField] private string noteTitle = "Catatan";
    [TextArea(5, 12)]
    [SerializeField] private string noteContent;

    public string GetInteractionText()
    {
        return $"Read {noteTitle}";
    }

    public void Interact()
    {
        Debug.Log($"Reading Note: {noteTitle}\n{noteContent}");
    }
}