using Assets.Scripts.Infrastructure.StateMachine;
using System;
using UnityEngine;

namespace Assets.Scripts.Infrastructure.Foraging
{
    public abstract class FieldBaseState : IState
    {
        private FieldController controller;

        public abstract InteractableType InteractionType { get; }

        public abstract string InteractionText { get; set; }

        public FieldBaseState(FieldController fieldController)
        {
            this.controller = fieldController;
        }

        public abstract void OnEnter();

        public abstract void Update();

        public abstract void FixedUpdate();

        public abstract void OnExit();

        public abstract void Interact();
        public abstract void InteractHold();
        public abstract void InteractHoldCancel();
        public abstract float GetInteractProgress();
    }
}
