using UnityEngine;

namespace Assets.Scripts
{
    public class NPCInteractor : TapInteractable
    {
        public override void Interact()
        {
            Debug.Log("Talked to NPC!");
        }
    }
}
