using System;
using UnityEngine;

namespace _Scripts.Managers
{
    /// <summary>
    /// Holds the player's score until the full score system is implemented.
    /// </summary>
    public class ScoreManager : MonoBehaviour
    {

        public static ScoreManager Instance;
        
        public int Score { get; private set; }


        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            ResetScore();
        }

        public void AddScore(int amount)
        {
            Score += amount;
            GameUIManager.Instance?.UpdateScoreText(Score);
        }
        
        /// <summary>
        /// Resets the player's score to zero and updates the UI accordingly. This method can be called when starting a
        /// new game or when the player loses all lives.
        /// </summary>
        public void ResetScore()
        {
            Score = 0;
            GameUIManager.Instance?.UpdateScoreText(Score);
        }
    }
}