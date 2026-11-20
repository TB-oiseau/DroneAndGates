using UnityEngine;
using UnityEngine.InputSystem;

namespace SimulationCourse
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class DroneLift : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float climbAcceleration = 7f;

        private Rigidbody _body;

        private void Awake() => _body = GetComponent<Rigidbody>();

        private void FixedUpdate()
        {
            Keyboard kb = Keyboard.current;
            float climb = 0f;
            if (kb != null)
            {
                if (kb.spaceKey.isPressed) climb += 1f;
                if (kb.leftCtrlKey.isPressed) climb -= 1f;
            }

            float acceleration = Mathf.Max(0f, -Physics.gravity.y + climb * climbAcceleration);
            _body.AddRelativeForce(Vector3.up * acceleration, ForceMode.Acceleration);
        }
    }
}