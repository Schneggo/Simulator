using Infrastructure.Interaction;
using Infrastructure.UI;
using UnityEngine;

namespace Assets.Scripts
{
    public class CubeInteractor : MonoBehaviour, IInteractable
    {
        [SerializeField] private string interactableText = "[F] Interact";


        public void ShowInteractUI(PlayerUI playerUI)
        {
            playerUI.ShowInteractionUI(interactableText);
        }

        public void HideInteractUI(PlayerUI playerUI)
        {
            playerUI.HideInteractionUI();
        }

        public void Interact()
        {
            Debug.Log("Interacted with cube!");
        }
    }
}
