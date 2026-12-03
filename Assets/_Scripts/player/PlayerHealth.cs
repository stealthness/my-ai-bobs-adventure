using _Scripts.Managers;
using UnityEngine;

namespace _Scripts.player
{
    /// <summary>
    /// Tracks lives, the death sequence, and the player's respawn.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(PlayerMovement), typeof(PlayerController))]
    public class PlayerHealth : MonoBehaviour
    {
        private const int StartingLives = 3;

        [SerializeField] private BobGhost deathGhostPrefab;

        private Rigidbody2D _body;
        private PlayerMovement _movement;
        private PlayerController _controller;
        private SpriteRenderer _spriteRenderer;
        private BobGhost _deathGhost;
        private Vector2 _respawnPosition;
        private float _lastLifeLostTime = float.NegativeInfinity;
        private bool _isDying;
        private bool _isGameOver;

        public int Lives { get; private set; }

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _movement = GetComponent<PlayerMovement>();
            _controller = GetComponent<PlayerController>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
            //_respawnPosition = _body.position;
            _respawnPosition = Vector2.zero;
            Lives = StartingLives;
        }

        private void Start()
        {
            UpdateLivesUI();
        }

        public void LoseLife()
        {
            if (!isActiveAndEnabled || Lives <= 0 || _isDying || _lastLifeLostTime == Time.fixedTime)
            {
                return;
            }

            Camera gameCamera = Camera.main;
            if (deathGhostPrefab == null || !deathGhostPrefab.IsConfigured ||
                _spriteRenderer == null || gameCamera == null)
            {
                Debug.LogError("Player death requires a configured BobGhost prefab, SpriteRenderer and Main Camera.", this);
                return;
            }

            _isDying = true;
            _lastLifeLostTime = Time.fixedTime;
            Lives--;
            UpdateLivesUI();
            _movement.ResetAfterRespawn();
            _body.linearVelocity = Vector2.zero;
            _body.angularVelocity = 0f;
            _controller.enabled = false;
            _movement.enabled = false;
            _body.simulated = false;
            _spriteRenderer.enabled = false;
            _deathGhost = Instantiate(deathGhostPrefab, transform.position, Quaternion.identity);
            _deathGhost.transform.localScale = transform.lossyScale;
            _deathGhost.Play(gameCamera, _spriteRenderer, OnDeathGhostFinished);
        }

        private void OnDeathGhostFinished()
        {
            _deathGhost = null;
            if (Lives > 0)
            {
                Respawn();
            }
            else if (GameUIManager.Instance != null)
            {
                _isGameOver = true;
                GameUIManager.Instance.ShowGameOver();
            }
            else
            {
                Debug.LogError("No GameUIManager found. The game-over panel cannot be displayed.", this);
            }
        }

        public void RestartAfterGameOver()
        {
            if (!_isGameOver)
            {
                return;
            }

            Lives = StartingLives;
            _isGameOver = false;
            UpdateLivesUI();
            if (GameUIManager.Instance != null)
            {
                GameUIManager.Instance.HideGameOver();
            }
            Respawn();
        }

        private void Respawn()
        {
            transform.position = _respawnPosition;
            _body.linearVelocity = Vector2.zero;
            _body.angularVelocity = 0f;
            _movement.ResetAfterRespawn();
            _spriteRenderer.enabled = true;
            _body.simulated = true;
            _movement.enabled = true;
            _controller.enabled = true;
            _isDying = false;
        }

        private void OnDisable()
        {
            if (_deathGhost != null)
            {
                Destroy(_deathGhost.gameObject);
                _deathGhost = null;
            }
        }

        private void UpdateLivesUI()
        {
            if (GameUIManager.Instance == null)
            {
                Debug.LogError("No GameUIManager found in the scene. Lives cannot be displayed.", this);
                return;
            }

            GameUIManager.Instance.UpdateLives(Lives);
        }
    }
}