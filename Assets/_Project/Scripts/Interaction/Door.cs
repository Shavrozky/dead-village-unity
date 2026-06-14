
using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [Header("Door Settings")]
    [SerializeField] private string interactionText = "Open Door";
    [SerializeField] private Transform doorPivot;
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openSpeed = 6f;

    [Header("State")]
    [SerializeField] private bool isOpen;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    private void Awake()
    {
        if (doorPivot == null)
        {
            doorPivot = transform;
        }

        closedRotation = doorPivot.localRotation;
        openRotation = Quaternion.Euler(
            doorPivot.localEulerAngles.x,
            doorPivot.localEulerAngles.y + openAngle,
            doorPivot.localEulerAngles.z
        );
    }

    private void Update()
    {
        Quaternion targetRotation = isOpen ? openRotation : closedRotation;

        doorPivot.localRotation = Quaternion.Slerp(
            doorPivot.localRotation,
            targetRotation,
            openSpeed * Time.deltaTime
        );
    }

    public string GetInteractionText()
    {
        return isOpen ? "Close Door" : interactionText;
    }

    public void Interact()
    {
        isOpen = !isOpen;
    }
}