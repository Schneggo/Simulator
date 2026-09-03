using TMPro;
using UnityEngine;

namespace Infrastructure.UI
{
    public class PlayerUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text interactionText;
        [SerializeField] private GameObject interactionUI;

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
