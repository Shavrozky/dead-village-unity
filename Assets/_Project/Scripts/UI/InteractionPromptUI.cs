
using TMPro;
using UnityEngine;

public class InteractionPromptUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private GameObject promptRoot;
    [SerializeField] private TMP_Text promptText;

    [Header("Prompt Settings")]
    [SerializeField] private string defaultPrefix = "Press E";

    private void Update()
    {
        UpdatePrompt();
    }

    private void UpdatePrompt()
    {
        if (playerInteraction == null || promptRoot == null || promptText == null)
        {
            return;
        }

        IInteractable interactable = playerInteraction.CurrentInteractable;

        if (interactable == null)
        {
            promptRoot.SetActive(false);
            return;
        }

        promptRoot.SetActive(true);
        promptText.text = $"{defaultPrefix} - {interactable.GetInteractionText()}";
    }
}