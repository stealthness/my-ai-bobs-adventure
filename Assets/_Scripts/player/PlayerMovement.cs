using UnityEngine;

namespace _Scripts.player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float moveSpeed = 4f;
        [SerializeField, Min(0f)] private float jumpSpeed = 7f;
        [SerializeField, Min(0f)] private float coyoteTime = 0.1f;
        [SerializeField, Min(0f)] private float jumpBufferTime = 0.1f;

        private Rigidbody2D _body;
        private Collider2D _collider;
        private ContactFilter2D _groundFilter;
        private float _horizontalInput;
        private float _lastGroundedTime = float.NegativeInfinity;
        private float _jumpRequestedTime;
        private bool _jumpRequested;
        private bool _jumpRequestNeedsFirstCheck;
        private bool _jumpConsumedWhileGrounded;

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
            _jumpRequestNeedsFirstCheck = true;
            _jumpRequestedTime = Time.time;
        }

        public void CancelJump()
        {
            _jumpRequested = false;
            _jumpRequestNeedsFirstCheck = false;
        }

        public void ResetAfterRespawn()
        {
            CancelJump();
            _lastGroundedTime = float.NegativeInfinity;
            _jumpConsumedWhileGrounded = false;
        }

        private void FixedUpdate()
        {
            float verticalSpeed = _body.linearVelocity.y;
            bool grounded = _collider.IsTouching(_groundFilter);
            if (!grounded)
            {
                _jumpConsumedWhileGrounded = false;
            }
            else if (!_jumpConsumedWhileGrounded && verticalSpeed <= 0f)
            {
                _lastGroundedTime = Time.time;
            }

            bool jumpBuffered = _jumpRequested &&
                (_jumpRequestNeedsFirstCheck || Time.time - _jumpRequestedTime <= jumpBufferTime);
            if (jumpBuffered && verticalSpeed <= 0f && Time.time - _lastGroundedTime <= coyoteTime)
            {
                verticalSpeed = jumpSpeed;
                _lastGroundedTime = float.NegativeInfinity;
                _jumpConsumedWhileGrounded = true;
                CancelJump();
            }
            else if (_jumpRequested)
            {
                _jumpRequestNeedsFirstCheck = false;
                if (Time.time - _jumpRequestedTime >= jumpBufferTime)
                {
                    CancelJump();
                }
            }

            _body.linearVelocity = new Vector2(_horizontalInput * moveSpeed, verticalSpeed);
        }

        private void OnDisable()
        {
            _horizontalInput = 0f;
            CancelJump();
            _lastGroundedTime = float.NegativeInfinity;
            _jumpConsumedWhileGrounded = false;
            _body.linearVelocity = new Vector2(0f, _body.linearVelocity.y);
        }
    }
}
