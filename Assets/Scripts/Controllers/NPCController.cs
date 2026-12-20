using Assets.Scripts;
using Infrastructure.Interaction;
using UnityEngine;

namespace Infrastructure.NPC
{
    public class NPCController : MonoBehaviour, IInteractable
    {
        [SerializeField] private NPCSO npcSO;

        public InteractableType InteractableType => InteractableType.Tap;

        public string InteractionText { get => interactionText; set => interactionText = value; }

        [SerializeField] private string interactionText;

        private void Start()
        {
            interactionText = $"[F] Talk to {npcSO.FirstName} {npcSO.LastName}";
        }

        public void Interact(InteractionContext context)
        {
            Debug.Log("Hello");
        }

        public void InteractHold(InteractionContext context)
        {
            
        }

        public void InteractHoldCancel()
        {
            
        }

        public Transform GetTransform() => transform;
        public float GetInteractProgress() => 0f;

    }
}

