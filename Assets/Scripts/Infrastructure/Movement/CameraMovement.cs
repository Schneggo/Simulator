using UnityEngine;

namespace Infrastructure.Movement
{
    public class CameraMovement : MonoBehaviour
    {
        private PlayerInput input;
        [SerializeField] private Camera cam;
        [SerializeField] private Transform body;

        [Header("Mouse")]
        [SerializeField] private float SensX = 5f;
        [SerializeField] private float SensY = 5f;

        [SerializeField] private float lookAngleMin = -90f;
        [SerializeField] private float lookAngleMax = 90f;

        private float yRotation;
        private float xRotation;

        private void Start()
        {
            input = GetComponent<PlayerInput>();
            input.LockCursor();
        }

        private void Update()
        {
            Move();
        }

        public void Move()
        {
            Vector2 inputVector = input.GetMouseDeltaVector();

            var mouseX = inputVector.x * SensX * Time.deltaTime;
            var mouseY = inputVector.y * SensY * Time.deltaTime;

            yRotation += mouseX;
            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, lookAngleMin, lookAngleMax);

            cam.transform.localRotation = Quaternion.Euler(xRotation, 0, 0);

            body.Rotate(Vector3.up * mouseX);
        }
    }
}