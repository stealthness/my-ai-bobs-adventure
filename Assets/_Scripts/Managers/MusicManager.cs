using UnityEngine;
using UnityEngine.InputSystem;

namespace _Scripts.Managers
{
    [RequireComponent(typeof(AudioSource))]
    public class MusicManager : MonoBehaviour
    {
        private AudioSource _audioSource;
        private InputAction _toggleMusicAction;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
            _toggleMusicAction = new InputAction("Toggle Music", InputActionType.Button, "<Keyboard>/m");
        }

        private void OnEnable()
        {
            _toggleMusicAction.performed += OnToggleMusic;
            _toggleMusicAction.Enable();
        }

        private void Start()
        {
            if (!_audioSource.clip)
            {
                Debug.LogWarning("No audio clip assigned to the AudioSource.", this);
                return;
            }
            _audioSource.Play();
        }

        private void OnToggleMusic(InputAction.CallbackContext context)
        {
            _audioSource.mute = !_audioSource.mute;
        }

        private void OnDisable()
        {
            _toggleMusicAction.Disable();
            _toggleMusicAction.performed -= OnToggleMusic;
        }

        private void OnDestroy()
        {
            _toggleMusicAction.Dispose();
        }
    }
}