using System;
using System.Diagnostics;

namespace Assets.Scripts.Infrastructure.Foraging
{
    public class EmptyState : FieldBaseState
    {
        private string interactionText = "Press [F] to sow seed";

        private FieldController fieldController;

        private InteractableType interactableType = InteractableType.Tap;

        public override InteractableType InteractionType { get => interactableType; }

        public EmptyState(FieldController fieldController) : base(fieldController)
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
            if(fieldController.PlantedSeed != null && fieldController.WaterLevel > 0)
            {
                fieldController.ChangeState(fieldController.GrowingState);
            }

            if(fieldController.PlantedSeed != null && fieldController.WaterLevel <= 0)
            {
                fieldController.ChangeState(fieldController.NeedsWaterState);
            }

        }

        public override void Interact()
        {
            fieldController.PlantedSeed = fieldController.YourSeed;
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
}


