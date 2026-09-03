using UnityEngine;

namespace Infrastructure.Movement
{

    public class Movement : MonoBehaviour
    {
        private PlayerInput input;
        private CharacterController controller;

        [SerializeField] private float moveSpeed = 0;

        private void Start()
        {
            input = GetComponent<PlayerInput>();
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            Move();
        }

        private void Move()
        {
            var inputVector = input.GetMovementVectorNormalized();

            var vector3 = transform.right * inputVector.x + transform.forward * inputVector.y;

            controller.Move(vector3 * moveSpeed * Time.deltaTime);
        }

    }
}