using Infrastructure.UI;
using UnityEngine;

namespace Infrastructure.Interaction
{
    public interface IInteractable
    {
        public string InteractionText { get; set; }
        public void Interact();
        public Transform GetTransform();
    }
}
