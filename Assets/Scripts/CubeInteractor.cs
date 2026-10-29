using UnityEngine;

namespace Assets.Scripts
{
    public class CubeInteractor : TapInteractable
    {
        public override void Interact()
        {
            Debug.Log("Interacted with cube!");
        }
    }
}
