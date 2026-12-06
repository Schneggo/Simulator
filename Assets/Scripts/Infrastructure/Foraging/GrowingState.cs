using Assets.Scripts.Infrastructure.Foraging;
using System;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class GrowingState : FieldBaseState
{
    private string interactionText = "Hold [F] to water";

    private FieldController fieldController;

    private InteractableType interactableType = InteractableType.Tap;

    public override InteractableType InteractionType { get => interactableType; }

    public GrowingState(FieldController fieldController) : base(fieldController)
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
            fieldController.GrowthProgress += Time.deltaTime;
        }

        if(fieldController.GrowthProgress >= fieldController.PlantedSeed.Plant.GrowTime)
        {
            fieldController.ChangeState(fieldController.ReadyState);
        }

        float progress = Mathf.Clamp01(fieldController.GrowthProgress / fieldController.PlantedSeed.Plant.GrowTime);
        fieldController.UpdateVisual(progress);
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
