using Infrastructure.UI;

namespace Infrastructure.Interaction
{
    public interface IInteractable
    {
        public void Interact();
        public void ShowInteractUI(PlayerUI playerUI);
        public void HideInteractUI(PlayerUI playerUI);
    }
}
