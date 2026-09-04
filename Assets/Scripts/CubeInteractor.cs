using Infrastructure.Interaction;
using Infrastructure.UI;
using UnityEngine;

namespace Assets.Scripts
{
    public class CubeInteractor : MonoBehaviour, IInteractable
    {
        [SerializeField] private string interactableText = "[F] Interact";

        public string InteractionText { get => interactableText; set => interactableText = value; }

        public void Interact()
        {
            Debug.Log("Interacted with cube!");
        }

        public Transform GetTransform() => transform;
    }
}
