using UnityEngine;
using UnityEngine.InputSystem;

namespace _Scripts.Managers
{
    /// <summary>
    /// This class manages the background music in the game. It plays the assigned audio clip on start and allows
    /// toggling the music on and off using a keyboard input (default is the "M" key).
    /// </summary>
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

        private void Start()
        {
            if (!_audioSource.clip)
            {
                Debug.LogWarning("No audio clip assigned to the AudioSource.", this);
                return;
            }
            _audioSource.Play();
        }

        private void OnEnable()
        {
            _toggleMusicAction.performed += OnToggleMusic;
            _toggleMusicAction.Enable();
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

        private void OnToggleMusic(InputAction.CallbackContext context)
        {
            _audioSource.mute = !_audioSource.mute;
        }
    }
}