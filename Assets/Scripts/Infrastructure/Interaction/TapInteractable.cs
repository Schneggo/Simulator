using Infrastructure.Interaction;
using UnityEngine;

public class TapInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private string interactableText = "[F] Interact";

    public InteractableType InteractableType => InteractableType.Tap;

    public string InteractionText { get => interactableText; set => interactableText = value; }

    public Transform GetTransform() => transform;

    public virtual void Interact(InteractionContext context)
    {

    }

    // Tap interactables don't care about holding, so these are no-ops.
    public virtual void InteractHold(InteractionContext context)
    {
    }

    public virtual void InteractHoldCancel()
    {
    }

    public float GetInteractProgress() => 0f;
}
