using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace _Scripts.Managers
{
    /// <summary>
    /// Thsis class will manage the Game UI, it will display the score, number lives and the room name.
    /// </summary>
    public class GameUIManager : MonoBehaviour
    {

        public static GameUIManager Instance;
        
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private GameObject[] livesSprites;
        [SerializeField] private TextMeshProUGUI roomNameText;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        /// <summary>
        /// Updates the score text in the UI to reflect the current score. This method should be called whenever the
        /// player's score changes.
        /// </summary>
        /// <param name="score"></param>
        public void UpdateScoreText(int score)
        {
            scoreText.text = score.ToString();
        }

        public void UpdateLives(int lives)
        {
            for (int i = 0; i < livesSprites.Length; i++)
            {
                if (livesSprites[i] == null)
                {
                    Debug.LogError($"Life sprite at index {i} is not assigned.", this);
                    continue;
                }

                livesSprites[i].SetActive(i < lives);
            }
        }
    }
}