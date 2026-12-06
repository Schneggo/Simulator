using Assets.Scripts.Infrastructure.Foraging;
using System;
using UnityEngine;

public class NeedsWaterState : FieldBaseState
{
    private string interactionText = "Hold [F] to water";

    private FieldController fieldController;

    private InteractableType interactableType = InteractableType.Tap;

    public override InteractableType InteractionType { get => interactableType; }

    public NeedsWaterState(FieldController fieldController) : base(fieldController)
    {
        this.fieldController = fieldController;
    }

    public override string InteractionText
    {
        get => interactionText;
        set
        {
            interactionText = value;
        }
    }

    public override void FixedUpdate()
    {

    }

    public override void OnEnter()
    {

    }

    public override void OnExit()
    {

    }

    public override void Update()
    {
        if(fieldController.WaterLevel > 0)
        {
            fieldController.ChangeState(fieldController.GrowingState);
        }
    }

    public override void Interact()
    {
        
    }

    public override float GetInteractProgress()
    {
        return 0f;
    }

    public override void InteractHold()
    {
        fieldController.IsWatering = true;

        fieldController.Watering();
    }

    public override void InteractHoldCancel()
    {
        fieldController.IsWatering = false;
    }
}
