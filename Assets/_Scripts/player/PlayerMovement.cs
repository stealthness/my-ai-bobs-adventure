using UnityEngine;

namespace _Scripts.player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float moveSpeed = 4f;
        [SerializeField, Min(0f)] private float jumpSpeed = 7f;

        private Rigidbody2D _body;
        private Collider2D _collider;
        private ContactFilter2D _groundFilter;
        private float _horizontalInput;
        private bool _jumpRequested;

        public float HorizontalInput => _horizontalInput;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _collider = GetComponent<Collider2D>();
            _groundFilter = new ContactFilter2D { useTriggers = false };
            _groundFilter.SetNormalAngle(45f, 135f);
        }

        public void SetHorizontalInput(float input)
        {
            _horizontalInput = Mathf.Clamp(input, -1f, 1f);
        }

        public void RequestJump()
        {
            _jumpRequested = true;
        }

        public void CancelJump()
        {
            _jumpRequested = false;
        }

        private void FixedUpdate()
        {
            float verticalSpeed = _body.linearVelocity.y;
            if (_jumpRequested && verticalSpeed <= 0f && _collider.IsTouching(_groundFilter))
            {
                verticalSpeed = jumpSpeed;
            }

            _jumpRequested = false;
            _body.linearVelocity = new Vector2(_horizontalInput * moveSpeed, verticalSpeed);
        }

        private void OnDisable()
        {
            _horizontalInput = 0f;
            CancelJump();
            _body.linearVelocity = new Vector2(0f, _body.linearVelocity.y);
        }
    }
}
