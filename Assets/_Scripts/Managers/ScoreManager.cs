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

        public void AddScore(int amount)
        {
            Score += amount;
            GameUIManager.Instance?.UpdateScoreText(Score);
        }
    }
}