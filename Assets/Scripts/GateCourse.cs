using UnityEngine;

namespace SimulationCourse
{
    
    public sealed class GateCourse : MonoBehaviour
    {
        [SerializeField] private Transform[] _gates;
        [SerializeField] private Vector2 _halfOpening = new Vector2(2.1f, 1.6f);

        public int Passed { get; private set; }
        public int Hits { get; private set; }
        public float Elapsed { get; private set; }
        public bool Finished => Passed >= _gates.Length;

        private float _prevZ;
        private Vector3 _local;
        private bool _hasPrev;

        private void FixedUpdate()
        {
            if (Finished) return;
            if (Passed > 0) Elapsed += Time.fixedDeltaTime;

            Vector3 p = _gates[Passed].InverseTransformPoint(transform.position);
            _local = p;
            if (_hasPrev && _prevZ < 0f && p.z >= 0f
                && Mathf.Abs(p.x) <= _halfOpening.x && Mathf.Abs(p.y) <= _halfOpening.y)
            {
                Passed++;
                _hasPrev = false;
                return;
            }
            _prevZ = p.z;
            _hasPrev = true;
        }

        private void OnCollisionEnter(Collision c)
        {
            foreach (Transform gate in _gates)
                if (c.collider.transform.IsChildOf(gate.parent)) { Hits++; return; }
        }

        private void OnGUI()
        {
            GUI.skin.label.fontSize = 24;
            GUI.Label(new Rect(10, 10, 500, 40), $"Gates {Passed}/{_gates.Length}   Time {Elapsed:F1} s   Hits {Hits}");
            GUI.Label(new Rect(10, 50, 500, 40), $"local {_local.x:F1}  {_local.y:F1}  {_local.z:F1}");
        }
    }
}