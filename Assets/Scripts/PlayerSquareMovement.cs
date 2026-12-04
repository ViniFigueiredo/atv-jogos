using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace QuadradoNoQuadrado
{
    /// <summary>
    /// Controla o movimento do quadrado interno com WASD ou setas direcionais,
    /// mantendo-o sempre dentro dos limites do quadrado externo.
    /// </summary>
    public class PlayerSquareMovement : MonoBehaviour
    {
        [Header("Movimento")]
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private bool normalizeDiagonal = true;

        [Header("Limites (Quadrado Externo)")]
        [SerializeField] private SpriteRenderer outerBoundsRenderer;
        [SerializeField] private Vector2 fallbackBoundsCenter = Vector2.zero;
        [SerializeField] private Vector2 fallbackBoundsSize = new Vector2(7f, 7f);

        private SpriteRenderer _selfRenderer;

        public float MoveSpeed
        {
            get => moveSpeed;
            set => moveSpeed = Mathf.Max(0f, value);
        }

        public SpriteRenderer OuterBoundsRenderer
        {
            get => outerBoundsRenderer;
            set => outerBoundsRenderer = value;
        }

        private void Awake()
        {
            _selfRenderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            ClampPositionToBounds();
        }

        private void Update()
        {
            Vector2 input = ReadMovementInput();
            ApplyMovement(input, Time.deltaTime);
        }

        /// <summary>
        /// Aplica o deslocamento com base no vetor de entrada e restringe a posição ao quadrado externo.
        /// </summary>
        public void ApplyMovement(Vector2 input, float deltaTime)
        {
            if (normalizeDiagonal && input.sqrMagnitude > 1f)
            {
                input.Normalize();
            }

            if (input.sqrMagnitude > 0f)
            {
                Vector3 pos = transform.position;
                pos.x += input.x * moveSpeed * deltaTime;
                pos.y += input.y * moveSpeed * deltaTime;
                transform.position = pos;
            }

            ClampPositionToBounds();
        }

        private Vector2 ReadMovementInput()
        {
            Vector2 input = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input.x -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input.x += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) input.y -= 1f;
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) input.y += 1f;
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            input.x = Input.GetAxisRaw("Horizontal");
            input.y = Input.GetAxisRaw("Vertical");
#endif

            return input;
        }

        private void ClampPositionToBounds()
        {
            Vector2 outerCenter;
            Vector2 outerExtents;

            if (outerBoundsRenderer != null)
            {
                Bounds outerBounds = outerBoundsRenderer.bounds;
                outerCenter = outerBounds.center;
                outerExtents = outerBounds.extents;
            }
            else
            {
                outerCenter = fallbackBoundsCenter;
                outerExtents = fallbackBoundsSize * 0.5f;
            }

            Vector2 innerExtents = _selfRenderer != null
                ? (Vector2)_selfRenderer.bounds.extents
                : (Vector2)(transform.lossyScale * 0.5f);

            float minX = outerCenter.x - outerExtents.x + innerExtents.x;
            float maxX = outerCenter.x + outerExtents.x - innerExtents.x;
            float minY = outerCenter.y - outerExtents.y + innerExtents.y;
            float maxY = outerCenter.y + outerExtents.y - innerExtents.y;

            Vector3 pos = transform.position;
            pos.x = minX <= maxX ? Mathf.Clamp(pos.x, minX, maxX) : outerCenter.x;
            pos.y = minY <= maxY ? Mathf.Clamp(pos.y, minY, maxY) : outerCenter.y;
            transform.position = pos;
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 center = outerBoundsRenderer != null
                ? outerBoundsRenderer.bounds.center
                : (Vector3)fallbackBoundsCenter;
            Vector3 size = outerBoundsRenderer != null
                ? outerBoundsRenderer.bounds.size
                : new Vector3(fallbackBoundsSize.x, fallbackBoundsSize.y, 0.01f);

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(center, size);
        }
    }
}
