using Infrastructure.UI;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Infrastructure.Interaction
{
    public class Interactor : MonoBehaviour
    {
        private PlayerUI playerUI;
        private PlayerInput input;

        [SerializeField] private Camera cam;

        [SerializeField] private float interactDistance = 2f;

        [SerializeField] private LayerMask interactableLayer;

        private IInteractable lastInteractable;

        private InteractionContext context;

        private void Start()
        {
            input = GetComponent<PlayerInput>();
            playerUI = GetComponent<PlayerUI>();

            context = new InteractionContext(transform, GetComponent<InventoryController>());

            input.OnInteractPerformed += InteractPerformed;
            input.OnInteractHold += InteractHold;
            input.OnInteractCanceled += InteractCanceled;
        }

        private void InteractCanceled(object sender, EventArgs e)
        {
            lastInteractable?.InteractHoldCancel();
        }

        private void InteractPerformed(object sender, EventArgs e)
        {
            lastInteractable?.Interact(context);
        }

        private void InteractHold(object sender, EventArgs e)
        {
            lastInteractable?.InteractHold(context);
        }

        private void FixedUpdate()
        {
            lastInteractable = CheckForInteraction();
        }

        public IInteractable CheckForInteraction()
        {
            var interactableList = new List<IInteractable>();

            var colliders = Physics.OverlapSphere(transform.position, interactDistance, interactableLayer);
            
            foreach (var collider in colliders)
            {
                if(collider.TryGetComponent<IInteractable>(out var interactable))
                {
                    interactableList.Add(interactable);
                }        
            }

            return GetClosestInteractor(interactableList);
        }

        private IInteractable GetClosestInteractor(List<IInteractable> interactableList)
        { 
            IInteractable closestInteractable = null;

            foreach(var item in interactableList)
            {
                if(closestInteractable == null)
                {
                    closestInteractable = item;
                }
                else
                {
                    if (Vector3.Distance(transform.position, item.GetTransform().position) < Vector3.Distance(transform.position, closestInteractable.GetTransform().position))
                    {
                        closestInteractable = item;
                    }
                }
            }

            return closestInteractable;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, interactDistance);
        }
    }
}
