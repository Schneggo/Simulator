using Assets.Scripts.Infrastructure.Foraging;
using System;
using UnityEngine;

public class ReadyState : FieldBaseState
{
    private string interactionText = "Press [F] to harvest";

    private FieldController fieldController;

    private InteractableType interactableType = InteractableType.Tap;

    public override InteractableType InteractionType { get => interactableType; }

    public ReadyState(FieldController fieldController) : base(fieldController)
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

    }

    public override void Interact()
    {
        fieldController.ClearVisual();

        fieldController.ChangeState(fieldController.EmptyState);

        fieldController.GrowthProgress = 0f;

        fieldController.PlantedSeed = null;
    }

    public override float GetInteractProgress()
    {
        return 0f;
    }

    public override void InteractHold()
    {
        
    }

    public override void InteractHoldCancel()
    {
        
    }
}
