using UnityEngine;

namespace _Scripts.player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float moveSpeed = 4f;

        private Rigidbody2D _body;
        private float _horizontalInput;

        public float HorizontalInput => _horizontalInput;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
        }

        public void SetHorizontalInput(float input)
        {
            _horizontalInput = Mathf.Clamp(input, -1f, 1f);
        }

        private void FixedUpdate()
        {
            _body.linearVelocity = new Vector2(_horizontalInput * moveSpeed, _body.linearVelocity.y);
        }

        private void OnDisable()
        {
            _horizontalInput = 0f;
            _body.linearVelocity = new Vector2(0f, _body.linearVelocity.y);
        }
    }
}
