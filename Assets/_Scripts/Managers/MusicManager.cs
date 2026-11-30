using System;
using Unity.VisualScripting;
using UnityEngine;

namespace _Scripts.Managers
{
    
    [RequireComponent(typeof(AudioSource))]
    public class MusicManager : MonoBehaviour
    {
        private AudioSource _audioSource;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
        }

        private void Start()
        {

            if (!_audioSource.clip)
            {
                Debug.LogWarning("No audio clip assigned to the AudioSource.");
                return;
            }
            _audioSource.Play();

                
        }
        
    }
}