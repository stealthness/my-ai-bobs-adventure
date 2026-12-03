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
        
        private int _score;
        
        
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
            _score = 0;
        }

        /// <summary>
        /// Updates the score text in the UI to reflect the current score. This method should be called whenever the
        /// player's score changes.
        /// </summary>
        /// <param name="score"></param>
        public void UpdateScoreText(int score)
        {
            scoreText.text = _score.ToString();
        }
    }
}