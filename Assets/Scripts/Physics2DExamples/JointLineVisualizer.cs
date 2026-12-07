using UnityEngine;

namespace Physics2DExamples
{
    [ExecuteAlways]
    [RequireComponent(typeof(LineRenderer))]
    public class JointLineVisualizer : MonoBehaviour
    {
        [SerializeField] private Transform pointA;
        [SerializeField] private Transform pointB;
        [SerializeField] private bool drawAsSpringCoil;
        [SerializeField] private int coilSegments = 14;
        [SerializeField] private float coilAmplitude = 0.14f;
        [SerializeField] private float zOffset = -0.05f;

        private LineRenderer _line;

        private void Awake()
        {
            _line = GetComponent<LineRenderer>();
        }

        private void LateUpdate()
        {
            if (_line == null) _line = GetComponent<LineRenderer>();
            if (pointA == null || pointB == null || _line == null) return;

            Vector3 a = pointA.position;
            Vector3 b = pointB.position;
            a.z = zOffset;
            b.z = zOffset;

            if (!drawAsSpringCoil)
            {
                _line.positionCount = 2;
                _line.SetPosition(0, a);
                _line.SetPosition(1, b);
                return;
            }

            int count = Mathf.Max(4, coilSegments);
            _line.positionCount = count + 1;

            Vector3 delta = b - a;
            Vector3 dir = delta.sqrMagnitude > 0.0001f ? delta.normalized : Vector3.down;
            Vector3 perp = new Vector3(-dir.y, dir.x, 0f);

            for (int i = 0; i <= count; i++)
            {
                float t = (float)i / count;
                Vector3 pos = Vector3.Lerp(a, b, t);
                if (i > 0 && i < count)
                {
                    float side = (i % 2 == 0) ? 1f : -1f;
                    pos += perp * (coilAmplitude * side);
                }
                pos.z = zOffset;
                _line.SetPosition(i, pos);
            }
        }
    }
}
