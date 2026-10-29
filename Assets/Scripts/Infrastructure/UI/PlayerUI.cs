using Infrastructure.Interaction;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Infrastructure.UI
{
    public class PlayerUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text interactionText;
        [SerializeField] private GameObject interactionUI;

        [SerializeField] private Image holdInteractionImage;
        [SerializeField] private GameObject holdInteractionUI;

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
                ShowInteractionUI(interactable.InteractionText, interactable.InteractableType);
                var progress = GetInteractableProgress(interactable);

                holdInteractionImage.fillAmount = progress;
            }
            else
            {
                HideInteractionUI();
            }
        }

        public void ShowInteractionUI(string interactableName, InteractableType interactableType)
        {
            if(interactableType == InteractableType.Hold)
            {
                holdInteractionUI.SetActive(true);
            }
            else
            {
                interactionText.text = interactableName;
                interactionUI.SetActive(true);
            }

        }

        public void HideInteractionUI()
        {
            interactionText.text = string.Empty;
            interactionUI.SetActive(false);
            holdInteractionUI.SetActive(false);
            holdInteractionImage.fillAmount = 0f;
        }

        private float GetInteractableProgress(IInteractable interactable)
        {
            return interactable?.GetInteractProgress() ?? 0f;
        }
    }
}
