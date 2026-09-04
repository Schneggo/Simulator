using Infrastructure.Interaction;
using TMPro;
using UnityEngine;

namespace Infrastructure.UI
{
    public class PlayerUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text interactionText;
        [SerializeField] private GameObject interactionUI;

        private Interactor interactor;

        private void Awake()
        {
            interactor = GetComponent<Interactor>();
        }

        private void Update()
        {
            var interactable = interactor.CheckForInteraction();
            
            if(interactable != null)
            {
                ShowInteractionUI(interactable.InteractionText);
            }
            else
            {
                HideInteractionUI();
            }
        }

        public void ShowInteractionUI(string interactableName)
        {
            interactionText.text = interactableName;
            interactionUI.SetActive(true);
        }

        public void HideInteractionUI()
        {
            interactionText.text = string.Empty;
            interactionUI.SetActive(false);
        }
    }
}
