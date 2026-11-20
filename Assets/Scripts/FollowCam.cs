using UnityEngine;

namespace SimulationCourse
{
    public sealed class FollowCam : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Vector3 _offset = new Vector3(0f, 2f, -6f);
        [SerializeField, Min(0.01f)] private float _smooth = 0.15f;

        private void LateUpdate()
        {
            Quaternion yaw = Quaternion.Euler(0f, _target.eulerAngles.y, 0f);
            Vector3 wanted = _target.position + yaw * _offset;
            transform.position = Vector3.Lerp(transform.position, wanted, 1f - Mathf.Exp(-Time.deltaTime / _smooth));
            transform.LookAt(_target.position + Vector3.up * 0.5f);
        }
    }
}