using UnityEngine;

namespace _Scripts
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float moveSpeed = 4f;

        private Rigidbody2D body;
        private float horizontalInput;

        public float HorizontalInput => horizontalInput;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        public void SetHorizontalInput(float input)
        {
            horizontalInput = Mathf.Clamp(input, -1f, 1f);
        }

        private void FixedUpdate()
        {
            body.linearVelocity = new Vector2(horizontalInput * moveSpeed, body.linearVelocity.y);
        }

        private void OnDisable()
        {
            horizontalInput = 0f;
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
        }
    }
}
