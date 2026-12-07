using UnityEngine;

namespace Physics2DExamples
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class InitialVelocity2D : MonoBehaviour
    {
        [SerializeField] private Vector2 initialLinearVelocity;
        [SerializeField] private float initialAngularVelocity;

        private void Start()
        {
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            rb.linearVelocity = initialLinearVelocity;
            rb.angularVelocity = initialAngularVelocity;
        }
    }
}
