using Infrastructure.Interaction;
using UnityEngine;

[RequireComponent(typeof(Timer))]
public class HoldInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private string interactionText = "[F] Interact";

    public InteractableType InteractableType => InteractableType.Hold;

    public string InteractionText { get => interactionText; set => interactionText = value; }

    public float InteractionTime { get; set; } = 3f;

    public Transform GetTransform() => transform;

    public Timer timer;

    public void Awake()
    {
        timer = GetComponent<Timer>();
        timer.OnTimerCompleted += Timer_OnTimerCompleted;
        

    }

    private void Timer_OnTimerCompleted(object sender, System.EventArgs e)
    {
        Debug.Log("Holding completed");
    }

    public virtual void Interact(InteractionContext context)
    {

    }

    public virtual void InteractHold(InteractionContext context)
    {
        timer.StartTimer();
        Debug.Log("Timer started");
    }

    public virtual void InteractHoldCancel()
    {
        if (timer.IsRunning)
        {
            timer.StopTimer();
            Debug.Log("Holding canceled!");
        }
    }
    public float GetInteractProgress() => 1f - timer.Progress;
}
