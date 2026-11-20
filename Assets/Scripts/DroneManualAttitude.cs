using UnityEngine;
using UnityEngine.InputSystem;

namespace SimulationCourse
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class DroneManualAttitude : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float pitchAcceleration = 4f;
        [SerializeField, Min(0f)] private float rollAcceleration = 4f;
        [SerializeField, Min(0f)] private float yawAcceleration = 2f;

        private Rigidbody _body;

        private void Awake() => _body = GetComponent<Rigidbody>();

        private void FixedUpdate()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            float pitch = Axis(kb.wKey.isPressed, kb.sKey.isPressed);
            float roll = Axis(kb.aKey.isPressed, kb.dKey.isPressed);
            float yaw = Axis(kb.eKey.isPressed, kb.qKey.isPressed);

            _body.AddRelativeTorque(
                new Vector3(pitch * pitchAcceleration, yaw * yawAcceleration, roll * rollAcceleration),
                ForceMode.Acceleration);
        }

        private static float Axis(bool plus, bool minus) => (plus ? 1f : 0f) - (minus ? 1f : 0f);
    }
}