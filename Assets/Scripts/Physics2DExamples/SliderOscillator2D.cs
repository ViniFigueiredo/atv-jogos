using UnityEngine;

namespace Physics2DExamples
{
    [RequireComponent(typeof(SliderJoint2D))]
    public class SliderOscillator2D : MonoBehaviour
    {
        [SerializeField] private float speed = 2.6f;
        [SerializeField] private float maxMotorForce = 45f;

        private SliderJoint2D _slider;
        private float _direction = 1f;

        private void Awake()
        {
            _slider = GetComponent<SliderJoint2D>();
        }

        private void Start()
        {
            ApplyMotor();
        }

        private void FixedUpdate()
        {
            if (_slider == null) return;

            if (_slider.limitState == JointLimitState2D.UpperLimit && _direction > 0f)
            {
                _direction = -1f;
                ApplyMotor();
            }
            else if (_slider.limitState == JointLimitState2D.LowerLimit && _direction < 0f)
            {
                _direction = 1f;
                ApplyMotor();
            }
        }

        private void ApplyMotor()
        {
            JointMotor2D motor = _slider.motor;
            motor.motorSpeed = speed * _direction;
            motor.maxMotorTorque = maxMotorForce;
            _slider.motor = motor;
            _slider.useMotor = true;
        }
    }
}
