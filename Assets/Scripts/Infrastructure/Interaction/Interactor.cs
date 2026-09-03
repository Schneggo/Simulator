using Infrastructure.UI;
using System;
using UnityEngine;

namespace Infrastructure.Interaction
{
    public class Interactor : MonoBehaviour
    {
        private PlayerUI playerUI;
        private PlayerInput input;

        [SerializeField] private Camera cam;

        [SerializeField] private float interactDistance = 3f;

        [SerializeField] private LayerMask interactableLayer;

        private IInteractable lastInteractable;


        private void Start()
        {
            input = GetComponent<PlayerInput>();
            playerUI = GetComponent<PlayerUI>();

            input.OnInteractPerformed += InteractPerformed;
        }

        private void InteractPerformed(object sender, EventArgs e)
        {
            lastInteractable?.Interact();
        }

        private void FixedUpdate()
        {
            CheckForInteraction();
        }

        private void CheckForInteraction()
        {
            RaycastHit hit;

            if (Physics.Raycast(cam.transform.position, cam.transform.TransformDirection(Vector3.forward), out hit, interactDistance, interactableLayer))
            {
                lastInteractable = hit.collider.gameObject.GetComponent<IInteractable>();
                lastInteractable?.ShowInteractUI(playerUI);
            }
            else
            {
                lastInteractable?.HideInteractUI(playerUI);
                lastInteractable = null;
            }
        }
    }
}
