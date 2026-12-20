using UnityEngine;

namespace Assets.Scripts
{
    public class NPCInteractor : TapInteractable
    {
        public override void Interact(InteractionContext context)
        {
            Debug.Log("Talked to NPC!");
        }
    }
}
