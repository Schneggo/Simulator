using UnityEngine;

public class CubeHoldInteractor : HoldInteractable
{
    public override void Interact()
    {
        Debug.Log("Held cube interaction completed!");
    }
}
