using Infrastructure.UI;
using UnityEngine;

namespace Infrastructure.Interaction
{
    public interface IInteractable
    {
        public InteractableType InteractableType { get; }
        public string InteractionText { get; set; }
        public void Interact(InteractionContext context);
        public void InteractHold(InteractionContext context);
        public void InteractHoldCancel();
        public float GetInteractProgress();
        public Transform GetTransform();
    }
}
