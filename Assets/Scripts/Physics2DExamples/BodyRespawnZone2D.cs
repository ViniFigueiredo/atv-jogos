using UnityEngine;

namespace Physics2DExamples
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class BodyRespawnZone2D : MonoBehaviour
    {
        [SerializeField] private Vector2 respawnPosition;
        [SerializeField] private float minY = -10f;
        [SerializeField] private float maxX = 100f;
        [SerializeField] private Vector2 respawnVelocity = Vector2.zero;

        private Rigidbody2D _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            Vector2 pos = _rb.position;
            if (pos.y < minY || pos.x > maxX)
            {
                _rb.position = respawnPosition;
                _rb.linearVelocity = respawnVelocity;
                _rb.angularVelocity = 0f;
                _rb.rotation = 0f;
            }
        }
    }
}
